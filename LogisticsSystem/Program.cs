using LogisticsSystem.Forms;

namespace LogisticsSystem;

internal static class Program
{
    /// <summary>Punto de entrada principal de la aplicación.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
