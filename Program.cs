namespace FaceLab;

internal static class Program
{
    // Windows Forms arayüzünü tek bir UI iş parçacığında başlatır.
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
