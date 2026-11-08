using RecallFrame.Core.Interfaces;

namespace RecallFrame.WinForms.Forms.Content;

// الاستدعاء من MdiNavigationService:
//   new AiDescriptionForm(id, new ScreenshotRepository(), this)
// describer اختياري: إلى أن يوجد تنفيذ حقيقي لـGemini يبقى null وزر Generate معطّل.
public partial class AiDescriptionForm : Form
{
    private const int MaxGeneratedLength = 20_000; // سقف معقول لما يرجعه المزوّد (العمود NVARCHAR(MAX))
    private static readonly TimeSpan GenerateTimeout = TimeSpan.FromSeconds(60);

    private static readonly Color Ok = Color.FromArgb(46, 125, 80);
    private static readonly Color Error = Color.FromArgb(176, 58, 46);
    private static readonly Color Muted = Color.FromArgb(110, 128, 149);
    private static readonly Color BtnOn = Color.FromArgb(92, 132, 204);
    private static readonly Color BtnOff = Color.FromArgb(190, 203, 232);
    private static readonly Color SaveOn = Color.FromArgb(69, 112, 188);

    private readonly int _screenshotId;
    private readonly IScreenshotRepository? _screenshots;
    private readonly INavigationService? _navigation;
    private readonly IImageDescriptionService? _describer;

    private string _imagePath = "";
    private string _savedText = "";   // آخر نص محفوظ فعليًا في القاعدة
    private bool _loaded;
    private bool _busy;
    private CancellationTokenSource? _cts;

    // يحتاجه Visual Studio Designer فقط.
    public AiDescriptionForm()
    {
        InitializeComponent();
        pnlScroll.SizeChanged += (_, _) => UpdateLayoutMode();
        layoutPanel.SizeChanged += (_, _) => UpdateWrapWidths();
    }

    public AiDescriptionForm(int screenshotId, IScreenshotRepository screenshots,
        INavigationService navigation, IImageDescriptionService? describer = null) : this()
    {
        _screenshotId = screenshotId;
        _screenshots = screenshots ?? throw new ArgumentNullException(nameof(screenshots));
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _describer = describer;
    }

    private async void AiDescriptionForm_Load(object? sender, EventArgs e)
    {
        UpdateLayoutMode();
        UpdateWrapWidths();
        UpdatePlaceholder();
        if (_screenshots is null) { ApplyState(); return; } // وضع الـDesigner

        try
        {
            var item = await _screenshots.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;
            if (item is null) { ShowStatus("Screenshot not found.", Error); ApplyState(); return; }

            _imagePath = item.FilePath;
            _savedText = item.AiDescription ?? "";
            txtDescription.Text = _savedText;
            _loaded = true;
            await LoadImageAsync(_imagePath);
            if (IsDisposed) return;
            ApplyState();
        }
        catch (Exception ex)
        {
            if (!IsDisposed) { ShowStatus("Could not load screenshot: " + ex.Message, Error); ApplyState(); }
        }
    }

    // ---------- الصورة (بدون قفل الملف، مع التخلص من الصورة القديمة) ----------
    private async Task LoadImageAsync(string path)
    {
        try
        {
            var bytes = await File.ReadAllBytesAsync(path);
            using var stream = new MemoryStream(bytes);
            using var loaded = Image.FromStream(stream);
            var fresh = new Bitmap(loaded);
            if (IsDisposed) { fresh.Dispose(); return; }

            var old = picPreview.Image;
            picPreview.Image = fresh;
            old?.Dispose();
            lblImageMissing.Visible = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
        {
            if (IsDisposed) return;
            var old = picPreview.Image;
            picPreview.Image = null;
            old?.Dispose();
            lblImageMissing.Visible = true;
        }
    }

    // ---------- الحالة العامة ----------
    private bool IsDirty => txtDescription.Text != _savedText;
    private bool CanGenerate => _describer is not null && _loaded && !_busy && chkConsent.Checked && !lblImageMissing.Visible;

    private void ApplyState()
    {
        chkConsent.Enabled = _describer is not null && _loaded && !_busy;
        btnGenerate.Enabled = CanGenerate;
        btnGenerate.BackColor = btnGenerate.Enabled ? BtnOn : BtnOff;
        txtDescription.ReadOnly = !_loaded || _busy;
        btnSave.Enabled = _loaded && !_busy && IsDirty;
        btnSave.BackColor = btnSave.Enabled ? SaveOn : BtnOff;
        btnBack.Enabled = _navigation is not null && !_busy;
        prgGenerate.Visible = _busy && _cts is not null;

        lblGenerateNote.Text = _describer is null ? "Gemini integration is not configured."
            : lblImageMissing.Visible && _loaded ? "The image file is missing, so it cannot be sent."
            : "";
        UpdateWrapWidths();
    }

    private void ShowStatus(string text, Color color)
    {
        lblStatus.ForeColor = color;
        lblStatus.Text = text;
    }

    private void UpdatePlaceholder() => lblPlaceholder.Visible = txtDescription.TextLength == 0;

    // ---------- الأحداث ----------
    private void txtDescription_TextChanged(object? sender, EventArgs e)
    {
        UpdatePlaceholder();
        if (!_loaded) return;
        if (IsDirty) ShowStatus("Unsaved changes.", Muted);
        else ShowStatus("", Muted);
        ApplyState();
    }

    private void lblPlaceholder_Click(object? sender, EventArgs e) => txtDescription.Focus();

    private void chkConsent_CheckedChanged(object? sender, EventArgs e) => ApplyState(); // لا يرسل شيئًا أبدًا

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (_navigation is null || _busy) return;
        if (IsDirty && MessageBox.Show(this, "You have unsaved changes. Leave without saving?", "Unsaved changes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        _navigation.OpenScreenshotDetails(_screenshotId);
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_screenshots is null || !_loaded || _busy) return;

        var text = txtDescription.Text.Trim();
        if (text.Length == 0)
        {
            ShowStatus("Description cannot be empty.", Error);
            return;
        }

        _busy = true; ApplyState();
        try
        {
            await _screenshots.UpdateAiDescriptionAsync(_screenshotId, text);
            if (IsDisposed) return;
            _savedText = text;
            if (txtDescription.Text != text) txtDescription.Text = text;
            ShowStatus("Description saved.", Ok);
        }
        catch (Exception ex)
        {
            // النص يبقى في المربع والقيمة القديمة في القاعدة لم تتغير.
            if (!IsDisposed) ShowStatus("Could not save: " + ex.Message, Error);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) ApplyState();
        }
    }

    private async void btnGenerate_Click(object? sender, EventArgs e)
    {
        // لا إرسال بدون: مزوّد حقيقي + موافقة صريحة + عدم وجود عملية شغالة.
        if (_describer is null || !chkConsent.Checked || !CanGenerate) return;

        if (txtDescription.TextLength > 0 && MessageBox.Show(this,
                "Replace the current text with the generated description?", "Generate description",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        _cts?.Dispose();
        _cts = new CancellationTokenSource(GenerateTimeout);
        _busy = true;
        ShowStatus("Generating…", Muted);
        ApplyState();
        try
        {
            var result = (await _describer.DescribeAsync(_imagePath, _cts.Token))?.Trim();
            if (IsDisposed) return;
            if (string.IsNullOrWhiteSpace(result))
            {
                ShowStatus("Gemini returned an empty description.", Error);
            }
            else
            {
                if (result.Length > MaxGeneratedLength) result = result[..MaxGeneratedLength];
                txtDescription.Text = result; // لا حفظ تلقائي: المستخدم يراجع ثم يضغط Save
                ShowStatus("Description generated. Review it, then click Save description.", Ok);
            }
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) ShowStatus("Generation timed out or was cancelled.", Error);
        }
        catch (Exception ex)
        {
            if (!IsDisposed) ShowStatus("Could not generate a description: " + ex.Message, Error);
        }
        finally
        {
            _busy = false;
            _cts?.Dispose();
            _cts = null;
            if (!IsDisposed)
            {
                chkConsent.Checked = false; // كل إرسال يحتاج موافقة جديدة
                ApplyState();
            }
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _cts?.Cancel();
        picPreview.Image?.Dispose();
        picPreview.Image = null;
        base.OnFormClosed(e);
    }

    // ---------- تخطيط متجاوب ----------
    // عريض: عمودان. ضيق: الصورة فوق اللوحة مع تمرير عمودي.
    private void UpdateLayoutMode()
    {
        int width = pnlScroll.ClientSize.Width;
        if (width <= 0) return;

        bool narrow = width < LogicalToDeviceUnits(900);

        layoutContent.SuspendLayout();
        if (narrow)
        {
            layoutContent.ColumnStyles[0].SizeType = SizeType.Percent; layoutContent.ColumnStyles[0].Width = 100F;
            layoutContent.ColumnStyles[1].SizeType = SizeType.Absolute; layoutContent.ColumnStyles[1].Width = 0F;
            layoutContent.RowStyles[0].SizeType = SizeType.Absolute; layoutContent.RowStyles[0].Height = LogicalToDeviceUnits(320);
            layoutContent.RowStyles[1].SizeType = SizeType.Absolute; layoutContent.RowStyles[1].Height = LogicalToDeviceUnits(640);
            layoutContent.SetCellPosition(pnlPanelCard, new TableLayoutPanelCellPosition(0, 1));
            pnlPreviewCard.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(16));
            pnlScroll.AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(320 + 640));
        }
        else
        {
            layoutContent.ColumnStyles[0].SizeType = SizeType.Percent; layoutContent.ColumnStyles[0].Width = 45F;
            layoutContent.ColumnStyles[1].SizeType = SizeType.Percent; layoutContent.ColumnStyles[1].Width = 55F;
            layoutContent.RowStyles[0].SizeType = SizeType.Percent; layoutContent.RowStyles[0].Height = 100F;
            layoutContent.RowStyles[1].SizeType = SizeType.Absolute; layoutContent.RowStyles[1].Height = 0F;
            layoutContent.SetCellPosition(pnlPanelCard, new TableLayoutPanelCellPosition(1, 0));
            pnlPreviewCard.Margin = new Padding(0, 0, LogicalToDeviceUnits(20), 0);
            pnlScroll.AutoScrollMinSize = new Size(0, LogicalToDeviceUnits(620));
        }
        layoutContent.ResumeLayout(true);
    }

    // النصوص الطويلة تلتف داخل عرض اللوحة الحالي (لا قص ولا تداخل عند أي DPI).
    private void UpdateWrapWidths()
    {
        int inner = layoutPanel.ClientSize.Width - layoutPanel.Padding.Horizontal;
        if (inner <= 0) return;

        int iconBlock = lblAiIcon.Width + lblAiIcon.Margin.Horizontal;
        lblGeminiSub.MaximumSize = new Size(Math.Max(50, inner - iconBlock), 0);

        int consent = inner - 2 - layoutConsent.Padding.Horizontal - lblConsentNote.Margin.Left;
        lblConsentNote.MaximumSize = new Size(Math.Max(50, consent), 0);

        lblGenerateNote.MaximumSize = new Size(Math.Max(50, inner), 0);
        lblHint.MaximumSize = new Size(Math.Max(50, inner), 0);

        int editor = pnlEditorInner.ClientSize.Width - pnlEditorInner.Padding.Horizontal;
        lblPlaceholder.MaximumSize = new Size(Math.Max(50, editor), 0);
    }
}
