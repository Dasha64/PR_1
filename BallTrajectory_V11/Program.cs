namespace BallTrajectory_V11;

internal static class Program
{
    /// <summary>
    ///  Точка входу застосунку.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new BallForm());
    }
}
