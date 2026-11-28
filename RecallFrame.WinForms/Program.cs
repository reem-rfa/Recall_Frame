
using System.Configuration;
using RecallFrame.DataAccess.Database;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Monitoring;
using RecallFrame.Services.OCR;
using RecallFrame.WinForms.Forms.Platform;

namespace RecallFrame.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Single source of truth: App.config -> RecallFrameDatabase.
        string? connectionString = ConfigurationManager.ConnectionStrings["RecallFrameDatabase"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            MessageBox.Show("Connection string 'RecallFrameDatabase' is missing from the app configuration. Rebuild the solution.",
                "RecallFrame", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // First start on a new machine: create RecallFrameDb from Database\000_RunAll.sql (existing data is never touched).
        try
        {
            DatabaseInitializer.EnsureCreated(connectionString, Path.Combine(AppContext.BaseDirectory, "Database"));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "RecallFrame could not open its database.\n\n" + ex.Message + "\n\n" +
                "How to fix: make sure SQL Server Express LocalDB is installed " +
                "(Visual Studio Installer > Individual components > SQL Server Express LocalDB), " +
                "then start RecallFrame again. Setup.bat checks all requirements and writes a log.",
                "RecallFrame", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        SqlConnectionFactory.Initialize(connectionString);

        using var mainForm = new MainForm();
        var ocrWorker = new OcrProcessingWorker(
            new ScreenshotRepository(),
            new ProcessingJobRepository(),
            new TesseractOcrService());

        ocrWorker.Start();
        mainForm.AutoDescriptions.Start();
        try
        {
            Application.Run(mainForm);
        }
        finally
        {
            Task.WhenAll(ocrWorker.StopAsync(), mainForm.AutoDescriptions.StopAsync())
                .GetAwaiter().GetResult();
        }
    }
}
