using RecallFrame.WinForms.Forms;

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
Roz
        Application.Run(new HomeForm());


        SqlConnectionFactory.Initialize(
            ConfigurationManager
                .ConnectionStrings["RecallFrameDatabase"]
                .ConnectionString);

        var screenshots = new ScreenshotRepository();
        var jobs = new ProcessingJobRepository();
        var ocr = new TesseractOcrService();

        var worker = new OcrProcessingWorker(
            screenshots,
            jobs,
            ocr);

        worker.Start();

        try
        {
            Application.Run(new MainForm());
        }
        finally
        {
            worker.StopAsync()
                .GetAwaiter()
                .GetResult();
        }
 main
    }
}

