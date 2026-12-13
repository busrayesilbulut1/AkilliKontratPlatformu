using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliKontratPlatformu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Impeccable Modern Vektör Tema (WXI)
            WindowsFormsSettings.ForceDirectXPaint();
            WindowsFormsSettings.SetDPIAware();
            UserLookAndFeel.Default.SetSkinStyle("WXI");

            Application.Run(new Form1());
        }
    }
}