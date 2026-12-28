using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GameRental_Core.Data;

namespace GameRental_WinForms;

internal static class Program
{
    // Точка входа в программу
    [STAThread]
    private static void Main()
    {
        // Русские даты и сортировка на любом компьютере
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2); // чёткие окна на экранах с масштабом 125–200 %
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetDefaultFont(new Font("Segoe UI", 10F));

        var db = new Database();
        try
        {
            db.Prepare();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть базу данных " + db.FileName + "\n\n" + ex.Message,
                "Прокат настольных игр", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm(db));
    }
}
