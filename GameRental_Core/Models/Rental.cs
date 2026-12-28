using System;

namespace GameRental_Core.Models;

// Одна выдача: какую игру, кому и на какой срок дали
public class Rental : Entity
{
    public int GameId { get; set; }
    public int ClientId { get; set; }
    public DateOnly DateOut { get; set; }        // когда выдали
    public DateOnly DatePlanned { get; set; }    // когда обещали вернуть
    public DateOnly? DateReturned { get; set; }  // когда вернули; null – ещё на руках
    public int PricePerDay { get; set; }         // цена на день выдачи: потом она может измениться

    public string GameTitle { get; set; } = "";  // эти три поля приходят из связанных таблиц
    public string ClientName { get; set; } = "";
    public string ClientPhone { get; set; } = "";

    public bool IsReturned => DateReturned != null;

    // Сутки проката: вернули в тот же день – считаем одни сутки
    public int Days => Math.Max(1, (DateReturned ?? Today).DayNumber - DateOut.DayNumber);

    public int Total => Days * PricePerDay;

    public int DaysOverdue => IsReturned ? 0 : Math.Max(0, Today.DayNumber - DatePlanned.DayNumber);

    public string State
    {
        get
        {
            if (IsReturned) return "возвращена";
            return DaysOverdue > 0 ? $"просрочена, дней: {DaysOverdue}" : "на руках";
        }
    }

    // Готовые строки для таблицы
    public string DateOutText => DateOut.ToString("dd.MM.yyyy");
    public string DatePlannedText => DatePlanned.ToString("dd.MM.yyyy");
    public string DateReturnedText => DateReturned?.ToString("dd.MM.yyyy") ?? "";

    public override string Caption => $"{GameTitle} – {ClientName}, {DateOutText}";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public override void Validate()
    {
        if (GameId == 0) throw new UserErrorException("Выберите игру.");
        if (ClientId == 0) throw new UserErrorException("Выберите клиента.");
        if (DateOut > Today) throw new UserErrorException("Дата выдачи ещё не наступила.");
        if (DatePlanned < DateOut) throw new UserErrorException("Дата возврата раньше даты выдачи.");
        if (DateReturned < DateOut) throw new UserErrorException("Игру не могли вернуть раньше, чем выдали.");
        if (DateReturned > Today) throw new UserErrorException("Дата возврата ещё не наступила.");
    }
}
