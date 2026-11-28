using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;

namespace RecallFrame.WinForms.Forms.Platform;

public partial class MainForm
{
    private async Task ShowAutoDescriptionSettingsAsync(Form owner)
    {
        ScreenshotSource? source = null;
        string? sourceError = null;
        try
        {
            source = await new SourceRepository().GetCurrentAsync();
        }
        catch (Exception error)
        {
            sourceError = "Could not read the active screenshot folder. " + error.Message;
        }

        if (owner.IsDisposed || owner.Disposing)
            return;

        ShowAutoDescriptionSettings(owner, source, sourceError);
    }

    private void ShowAutoDescriptionSettings(Form owner, ScreenshotSource? source, string? sourceError)
    {
        var approval = AutoDescriptions.Approval;
        var candidate = source is null ? null : new DescriptionApproval(
            source.SourceId, source.FolderPath, source.IncludeSubfolders);
        bool canEnable = AutoDescriptions.IsConfigured && candidate is not null;
        bool approvedHere = approval == candidate && approval is not null;
        int Px(int value) => owner.LogicalToDeviceUnits(value);
        Rectangle workArea = Screen.FromControl(owner).WorkingArea;

        using Form dialog = new()
        {
            Text = "Automatic descriptions",
            AutoScaleMode = AutoScaleMode.None,
            Font = new Font("Segoe UI", 10F),
            ClientSize = new Size(
                Math.Min(Px(565), workArea.Width - Px(24)),
                Math.Min(Px(330), workArea.Height - Px(48))),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };
        var viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(Px(18)),
            ColumnCount = 1,
            RowCount = 5
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < layout.RowCount; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label folder = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, Px(8)),
            Text = sourceError ?? (candidate is null
                ? "Choose and enable a folder in Screenshot Sources first."
                : "Active folder: " + candidate.FolderPath +
                    (candidate.IncludeSubfolders ? "\nIncludes subfolders." : ""))
        };
        Label disclosure = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, Px(8)),
            Text = "If enabled, RecallFrame sends eligible screenshots without saved descriptions from this folder to Google Gemini while the app is open. This includes existing and new screenshots. API usage may incur charges."
        };
        Label status = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, Px(8))
        };
        CheckBox enabled = new()
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Text = "Allow automatic descriptions for this folder",
            Checked = approvedHere,
            Enabled = canEnable || approvedHere,
            Margin = new Padding(0, 0, 0, Px(8))
        };
        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Margin = Padding.Empty
        };
        Button apply = new() { Text = "Apply", AutoSize = true, Padding = new Padding(Px(12), Px(3), Px(12), Px(3)) };
        Button cancel = new() { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, Padding = apply.Padding };
        void UpdateStatus()
        {
            status.Text = !AutoDescriptions.IsConfigured
                ? "Set GEMINI_API_KEY and restart RecallFrame to enable this feature."
                : approvedHere
                    ? AutoDescriptions.Status
                    : approval is not null
                        ? "Approval is paused for the previous folder or scope. Apply with the box cleared to remove it."
                        : "Automatic descriptions are off.";
        }

        UpdateStatus();
        using var statusTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        statusTimer.Tick += (_, _) => UpdateStatus();
        apply.Enabled = canEnable || approval is not null;
        apply.Click += (_, _) =>
        {
            try
            {
                AutoDescriptions.Apply(enabled.Checked ? candidate : null);
                dialog.DialogResult = DialogResult.OK;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(dialog, "Could not save automatic description settings. " + error.Message,
                    dialog.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        actions.Controls.Add(apply);
        actions.Controls.Add(cancel);
        layout.Controls.Add(folder, 0, 0);
        layout.Controls.Add(disclosure, 0, 1);
        layout.Controls.Add(enabled, 0, 2);
        layout.Controls.Add(status, 0, 3);
        layout.Controls.Add(actions, 0, 4);
        viewport.Controls.Add(layout);
        dialog.Controls.Add(viewport);
        dialog.CancelButton = cancel;
        // Bound auto-sized labels to the dialog width so long paths and status text wrap.
        dialog.Shown += (_, _) =>
        {
            int textWidth = viewport.ClientSize.Width - layout.Padding.Horizontal -
                dialog.LogicalToDeviceUnits(22);
            foreach (Label label in new[] { folder, disclosure, status })
                label.MaximumSize = new Size(Math.Max(1, textWidth), 0);
            statusTimer.Start();
        };
        ApplyAppearanceToDialog(dialog);
        dialog.ShowDialog(owner);
    }
}
