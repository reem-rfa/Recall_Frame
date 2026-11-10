using RecallFrame.WinForms.Forms;

namespace RecallFrame.WinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new HomeForm());
    }
}
