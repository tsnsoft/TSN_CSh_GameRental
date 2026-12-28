using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Reports;

namespace GameRental_Avalonia;

// Окно отчётов. Работает с любым отчётом через общего предка Report и не знает, какой именно выбран
public partial class ReportWindow : Window
{
    private readonly Database _db;

    public ReportWindow() : this(new Database())
    {
    }

    public ReportWindow(Database db)
    {
        InitializeComponent();
        _db = db;

        FromBox.SelectedDate = DateTime.Today.AddMonths(-1);
        ToBox.SelectedDate = DateTime.Today;
        ReportBox.ItemsSource = Report.All;
        ReportBox.SelectedIndex = 0; // вызовет Report_Changed и построит первый отчёт
    }

    private DateOnly From => DateOnly.FromDateTime(FromBox.SelectedDate ?? DateTime.Today);
    private DateOnly To => DateOnly.FromDateTime(ToBox.SelectedDate ?? DateTime.Today);

    private void Report_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (ReportBox.SelectedItem is not Report report) return;

        PeriodPanel.IsVisible = report.UsesPeriod;
        InfoText.Text = "";
        try
        {
            ReportText.Text = report.BuildText(_db, From, To);
        }
        catch (UserErrorException ex)
        {
            ReportText.Text = "";
            InfoText.Text = ex.Message;
        }
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (ReportBox.SelectedItem is not Report report) return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранение отчёта",
            SuggestedFileName = report.Name,
            DefaultExtension = "csv",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Таблица для Excel") { Patterns = new[] { "*.csv" } },
                new FilePickerFileType("Текст") { Patterns = new[] { "*.txt" } }
            }
        });
        if (file?.TryGetLocalPath() is not { } path) return; // нажали «Отмена»

        try
        {
            report.SaveToFile(path, _db, From, To);
            InfoText.Text = "Сохранено: " + path;
        }
        catch (Exception ex) when (ex is UserErrorException or IOException or UnauthorizedAccessException)
        {
            InfoText.Text = "Не удалось сохранить: " + ex.Message;
        }
    }

    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
