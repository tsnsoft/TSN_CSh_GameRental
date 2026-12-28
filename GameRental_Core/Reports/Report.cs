using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GameRental_Core.Data;

namespace GameRental_Core.Reports;

// Общий предок отчётов. Наследник решает, что показать, а печать и сохранение в файл здесь одни на всех
public abstract class Report
{
    public abstract string Name { get; }
    public abstract bool UsesPeriod { get; } // нужны ли отчёту даты "с" и "по"

    protected abstract string[] Headers { get; }
    protected abstract List<string[]> GetRows(Database db, DateOnly from, DateOnly to);
    protected abstract string GetSummary();

    // Все отчёты программы. Новый отчёт достаточно добавить сюда, окна менять не придётся
    public static List<Report> All => new() { new OverdueReport(), new RevenueReport() };

    public override string ToString() => Name;

    // Отчёт в виде текста с ровными столбцами
    public string BuildText(Database db, DateOnly from, DateOnly to)
    {
        CheckPeriod(from, to);
        var rows = GetRows(db, from, to);

        // Ширина столбца – самая длинная строка в нём
        int[] widths = Headers
            .Select((header, i) => rows.Select(r => r[i].Length).Append(header.Length).Max())
            .ToArray();

        var text = new StringBuilder();
        text.AppendLine(Name);
        if (UsesPeriod) text.AppendLine($"Период: {from:dd.MM.yyyy} – {to:dd.MM.yyyy}");
        text.AppendLine($"Составлен: {DateTime.Now:dd.MM.yyyy HH:mm}");
        text.AppendLine();
        text.AppendLine(FormatRow(Headers, widths));
        text.AppendLine(new string('-', widths.Sum() + 2 * (widths.Length - 1)));
        foreach (var row in rows)
        {
            text.AppendLine(FormatRow(row, widths));
        }
        if (rows.Count == 0) text.AppendLine("Записей нет");
        text.AppendLine();
        text.AppendLine(GetSummary());
        return text.ToString();
    }

    // Сохраняет отчёт: .csv открывается в Excel таблицей, любой другой файл – обычный текст
    public void SaveToFile(string fileName, Database db, DateOnly from, DateOnly to)
    {
        CheckPeriod(from, to);
        string text;
        if (Path.GetExtension(fileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
        {
            var lines = GetRows(db, from, to).Prepend(Headers).Select(r => string.Join(";", r.Select(QuoteCsv)));
            text = string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }
        else
        {
            text = BuildText(db, from, to);
        }
        File.WriteAllText(fileName, text, new UTF8Encoding(true)); // с меткой UTF-8 Excel верно покажет русские буквы
    }

    private void CheckPeriod(DateOnly from, DateOnly to)
    {
        if (UsesPeriod && to < from) throw new UserErrorException("Конец периода раньше начала.");
    }

    private static string FormatRow(string[] cells, int[] widths)
    {
        return string.Join("  ", cells.Select((cell, i) => cell.PadRight(widths[i]))).TrimEnd();
    }

    private static string QuoteCsv(string cell) => "\"" + cell.Replace("\"", "\"\"") + "\"";
}
