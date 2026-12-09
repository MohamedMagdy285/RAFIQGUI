namespace RAFIQ.NetworkServer;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        AntdUI.Localization.DefaultLanguage = "en-US";
        AntdUI.Config.TextRenderingHighQuality = true;
        AntdUI.Config.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        Application.Run(new ServerMainForm());
    }
}
