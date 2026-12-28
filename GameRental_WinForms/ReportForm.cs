using System;
using System.IO;
using System.Windows.Forms;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Reports;

namespace GameRental_WinForms;

// Окно отчётов. Работает с любым отчётом через общего предка Report и не знает, какой именно выбран
public partial class ReportForm : Form
{
    private readonly Database _db;

    public ReportForm(Database db)
    {
        InitializeComponent();
        _db = db;

        fromBox.Value = DateTime.Today.AddMonths(-1);
        toBox.Value = DateTime.Today;
        reportBox.Items.AddRange(Report.All.ToArray());
        reportBox.SelectedIndex = 0; // вызовет Report_Changed и построит первый отчёт
    }

    private DateOnly From => DateOnly.FromDateTime(fromBox.Value);
    private DateOnly To => DateOnly.FromDateTime(toBox.Value);

    private void Report_Changed(object? sender, EventArgs e)
    {
        if (reportBox.SelectedItem is not Report report) return;

        fromLabel.Visible = fromBox.Visible = toLabel.Visible = toBox.Visible = report.UsesPeriod;
        infoLabel.Text = "";
        try
        {
            reportText.Text = report.BuildText(_db, From, To);
        }
        catch (UserErrorException ex)
        {
            reportText.Text = "";
            infoLabel.Text = ex.Message;
        }
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        if (reportBox.SelectedItem is not Report report) return;

        using var dialog = new SaveFileDialog
        {
            Title = "Сохранение отчёта",
            FileName = report.Name,
            Filter = "Таблица для Excel (*.csv)|*.csv|Текст (*.txt)|*.txt"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            report.SaveToFile(dialog.FileName, _db, From, To);
            infoLabel.Text = "Сохранено: " + dialog.FileName;
        }
        catch (Exception ex) when (ex is UserErrorException or IOException or UnauthorizedAccessException)
        {
            infoLabel.Text = "Не удалось сохранить: " + ex.Message;
        }
    }
}
