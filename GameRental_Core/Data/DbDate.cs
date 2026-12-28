using System;
using System.Globalization;

namespace GameRental_Core.Data;

// В SQLite нет типа "дата", поэтому храним её строкой вида 2027-02-12
internal static class DbDate
{
    private const string Format = "yyyy-MM-dd";

    public static string ToText(DateOnly date) => date.ToString(Format, CultureInfo.InvariantCulture);

    public static DateOnly FromText(string text) => DateOnly.ParseExact(text, Format, CultureInfo.InvariantCulture);
}
