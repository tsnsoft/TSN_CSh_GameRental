using System;
using System.Collections.Generic;
using System.Linq;
using GameRental_Core.Data;

namespace GameRental_Core.Reports;

// Кто не вернул игру вовремя
public class OverdueReport : Report
{
    private int _count;

    public override string Name => "Должники на сегодня";
    public override bool UsesPeriod => false;

    protected override string[] Headers => new[] { "Клиент", "Телефон", "Игра", "Вернуть до", "Дней долга" };

    protected override List<string[]> GetRows(Database db, DateOnly from, DateOnly to)
    {
        var rows = db.Rentals.Find("", 2) // 2 – просроченные
            .OrderByDescending(r => r.DaysOverdue)
            .Select(r => new[] { r.ClientName, r.ClientPhone, r.GameTitle, r.DatePlannedText, r.DaysOverdue.ToString() })
            .ToList();
        _count = rows.Count;
        return rows;
    }

    protected override string GetSummary() => $"Всего просрочено выдач: {_count}";
}
