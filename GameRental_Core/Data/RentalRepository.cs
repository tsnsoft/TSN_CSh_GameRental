using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using GameRental_Core.Models;

namespace GameRental_Core.Data;

// Таблица Rentals, связанная с Games и Clients
public class RentalRepository : RepositoryBase<Rental>
{
    public static readonly string[] FilterNames = { "Все", "На руках", "Просроченные", "Возвращённые" };

    public RentalRepository(Database db) : base(db)
    {
    }

    protected override string TableName => "Rentals";

    // JOIN подставляет название игры и имя клиента вместо их номеров
    protected override string SelectSql => """
        SELECT r.Id, r.GameId, r.ClientId, r.DateOut, r.DatePlanned, r.DateReturned, r.PricePerDay,
               g.Title, c.FullName, c.Phone
        FROM Rentals r
        JOIN Games g   ON g.Id = r.GameId
        JOIN Clients c ON c.Id = r.ClientId
        ORDER BY r.DateOut DESC, r.Id DESC
        """;

    protected override string InsertSql => """
        INSERT INTO Rentals (GameId, ClientId, DateOut, DatePlanned, DateReturned, PricePerDay)
        VALUES ($game, $client, $out, $planned, $returned, $price)
        """;

    protected override string UpdateSql => """
        UPDATE Rentals
        SET GameId = $game, ClientId = $client, DateOut = $out, DatePlanned = $planned,
            DateReturned = $returned, PricePerDay = $price
        WHERE Id = $id
        """;

    protected override string DuplicateMessage => "Не удалось записать выдачу: проверьте игру и клиента.";

    protected override Rental Read(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        GameId = reader.GetInt32(1),
        ClientId = reader.GetInt32(2),
        DateOut = DbDate.FromText(reader.GetString(3)),
        DatePlanned = DbDate.FromText(reader.GetString(4)),
        DateReturned = reader.IsDBNull(5) ? null : DbDate.FromText(reader.GetString(5)),
        PricePerDay = reader.GetInt32(6),
        GameTitle = reader.GetString(7),
        ClientName = reader.GetString(8),
        ClientPhone = reader.GetString(9)
    };

    protected override void FillParameters(SqliteCommand command, Rental item)
    {
        command.Parameters.AddWithValue("$game", item.GameId);
        command.Parameters.AddWithValue("$client", item.ClientId);
        command.Parameters.AddWithValue("$out", DbDate.ToText(item.DateOut));
        command.Parameters.AddWithValue("$planned", DbDate.ToText(item.DatePlanned));
        command.Parameters.AddWithValue("$returned",
            item.DateReturned is DateOnly date ? DbDate.ToText(date) : DBNull.Value);
        command.Parameters.AddWithValue("$price", item.PricePerDay);
    }

    // Выдать можно только свободную коробку
    protected override void CheckBeforeSave(SqliteConnection connection, SqliteTransaction transaction, Rental item)
    {
        if (item.IsReturned) return;

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT Copies - (SELECT COUNT(*) FROM Rentals
                             WHERE GameId = $game AND DateReturned IS NULL AND Id <> $id)
            FROM Games WHERE Id = $game
            """;
        command.Parameters.AddWithValue("$game", item.GameId);
        command.Parameters.AddWithValue("$id", item.Id);
        if (Convert.ToInt32(command.ExecuteScalar()) <= 0)
        {
            throw new UserErrorException("Свободных коробок этой игры нет.");
        }
    }

    // Отметить возврат сегодняшним днём
    public void Return(Rental rental)
    {
        if (rental.IsReturned) throw new UserErrorException("Эта игра уже возвращена.");

        rental.DateReturned = DateOnly.FromDateTime(DateTime.Today);
        Update(rental);
    }

    // Поиск по игре или клиенту и фильтр по состоянию (номер строки в FilterNames)
    public List<Rental> Find(string text, int filter)
    {
        text = text.Trim();
        return GetAll()
            .Where(r => r.GameTitle.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                     || r.ClientName.Contains(text, StringComparison.CurrentCultureIgnoreCase))
            .Where(r => filter switch
            {
                1 => !r.IsReturned,
                2 => r.DaysOverdue > 0,
                3 => r.IsReturned,
                _ => true
            })
            .ToList();
    }
}
