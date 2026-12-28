using System;
using System.Collections.Generic;
using System.Linq;
using GameRental_Core.Data;

namespace GameRental_Core.Reports;

// Сколько заработала каждая игра. Считаем выдачи, закрытые в выбранный период
public class RevenueReport : Report
{
    private int _total;

    public override string Name => "Выручка за период";
    public override bool UsesPeriod => true;

    protected override string[] Headers => new[] { "Игра", "Выдач", "Суток", "Сумма, тг" };

    protected override List<string[]> GetRows(Database db, DateOnly from, DateOnly to)
    {
        var groups = db.Rentals.GetAll()
            .Where(r => r.DateReturned >= from && r.DateReturned <= to)
            .GroupBy(r => r.GameTitle)
            .OrderByDescending(g => g.Sum(r => r.Total))
            .ToList();

        _total = groups.Sum(g => g.Sum(r => r.Total));
        return groups
            .Select(g => new[]
            {
                g.Key, g.Count().ToString(), g.Sum(r => r.Days).ToString(), g.Sum(r => r.Total).ToString()
            })
            .ToList();
    }

    protected override string GetSummary() => $"Итого: {_total} тг";
}
