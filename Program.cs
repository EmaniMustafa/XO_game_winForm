namespace proje
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Veritabani.Olustur();

            Application.Run(new FrmMain());
        }
    }
}