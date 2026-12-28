using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GameRental_Core.Data;

namespace GameRental_Avalonia;

public partial class App : Application
{
    // Загружаем разметку App.axaml: тему оформления и общие стили
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Avalonia готова к работе: открываем базу и показываем главное окно
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var db = new Database();
            try
            {
                db.Prepare();
                desktop.MainWindow = new MainWindow(db);
            }
            catch (Exception ex)
            {
                // Без базы работать нельзя: показываем причину, после закрытия окна программа завершится
                desktop.MainWindow = new MessageWindow("Не удалось открыть базу данных " + db.FileName + "\n\n" + ex.Message);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
