using System.Configuration;
using RecallFrame.DataAccess.Database;
using RecallFrame.WinForms.Forms.Platform;

namespace RecallFrame.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Composition Root: هنا فقط تُنشأ التنفيذات الحقيقية (Repositories/Services) وتُمرَّر للفورمات.
        SqlConnectionFactory.Initialize(
            ConfigurationManager.ConnectionStrings["RecallFrameDatabase"].ConnectionString);
        Application.Run(new MainForm());
    }
}
