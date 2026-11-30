using LogisticsSystem.Forms;

namespace LogisticsSystem;

internal static class Program
{
    /// <summary>Application entry point.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
