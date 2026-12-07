namespace SkiResort;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Navigator.Run(new MainMenuForm());
    }
}
