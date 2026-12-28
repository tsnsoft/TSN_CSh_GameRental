using System;
using Microsoft.Data.Sqlite;

namespace GameRental_Core.Data;

// Примеры записей для новой базы. Все люди и телефоны вымышлены
internal static class SampleData
{
    public static void Fill(SqliteConnection connection, SqliteTransaction transaction)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Games (Title, Genre, MinPlayers, MaxPlayers, PricePerDay, Copies) VALUES
                ('Шахматы',             'Логическая',     2, 2,  300, 3),
                ('Шашки',               'Логическая',     2, 2,  200, 3),
                ('Го',                  'Логическая',     2, 2,  400, 1),
                ('Домино',              'Семейная',       2, 4,  200, 2),
                ('Лото',                'Семейная',       2, 10, 250, 2),
                ('Нарды',               'Логическая',     2, 2,  300, 2),
                ('Маджонг',             'Логическая',     4, 4,  700, 1),
                ('Тогызкумалак',        'Логическая',     2, 2,  300, 3),
                ('Крестики-нолики 5x5', 'Детская',        2, 2,  150, 2),
                ('Морской бой',         'Детская',        2, 2,  250, 2),
                ('Башня из брусков',    'На ловкость',    2, 8,  350, 2),
                ('Бирюльки',            'На ловкость',    1, 6,  200, 1);

            INSERT INTO Clients (FullName, Phone) VALUES
                ('Ахметов Данияр',   '+7 700 000 00 01'),
                ('Белова Анна',      '+7 700 000 00 02'),
                ('Волков Игорь',     '+7 700 000 00 03'),
                ('Жумабаева Алия',   '+7 700 000 00 04'),
                ('Иванов Пётр',      '+7 700 000 00 05'),
                ('Касымов Ерлан',    '+7 700 000 00 06'),
                ('Лебедева Мария',   '+7 700 000 00 07'),
                ('Мусин Тимур',      '+7 700 000 00 08'),
                ('Орлова Светлана',  '+7 700 000 00 09'),
                ('Сапарова Динара',  '+7 700 000 00 10');
            """;
        command.ExecuteNonQuery();

        // Номер игры, номер клиента, сколько дней назад выдали, на сколько дней, на какой день вернули (-1 – на руках).
        // Даты считаем от сегодняшнего дня, чтобы в отчётах всегда было что показать
        int[,] rentals =
        {
            { 1, 1, 60, 3, 3 }, { 7, 2, 55, 2, 4 }, { 8, 3, 48, 5, 5 }, { 11, 4, 40, 2, 1 },
            { 5, 5, 33, 7, 7 }, { 3, 6, 28, 3, 3 }, { 1, 7, 21, 4, 6 }, { 10, 8, 15, 2, 2 },
            { 4, 1, 12, 3, -1 }, { 7, 9, 9, 5, -1 }, { 8, 10, 6, 3, 3 }, { 2, 2, 4, 7, -1 },
            { 11, 5, 2, 3, -1 }, { 1, 4, 1, 5, -1 }
        };

        var today = DateOnly.FromDateTime(DateTime.Today);
        for (int i = 0; i < rentals.GetLength(0); i++)
        {
            var dateOut = today.AddDays(-rentals[i, 2]);
            int returnedAfter = rentals[i, 4];

            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO Rentals (GameId, ClientId, DateOut, DatePlanned, DateReturned, PricePerDay)
                SELECT Id, $client, $out, $planned, $returned, PricePerDay FROM Games WHERE Id = $game
                """;
            insert.Parameters.AddWithValue("$game", rentals[i, 0]);
            insert.Parameters.AddWithValue("$client", rentals[i, 1]);
            insert.Parameters.AddWithValue("$out", DbDate.ToText(dateOut));
            insert.Parameters.AddWithValue("$planned", DbDate.ToText(dateOut.AddDays(rentals[i, 3])));
            insert.Parameters.AddWithValue("$returned",
                returnedAfter < 0 ? DBNull.Value : DbDate.ToText(dateOut.AddDays(returnedAfter)));
            insert.ExecuteNonQuery();
        }
    }
}
