using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using GameRental_Core.Models;

namespace GameRental_Core.Data;

// Таблица Games
public class GameRepository : RepositoryBase<Game>
{
    public const string AllGenres = "Все жанры";

    public static readonly string[] SortNames = { "По названию", "По цене", "Сначала свободные" };

    public GameRepository(Database db) : base(db)
    {
    }

    protected override string TableName => "Games";

    // Вложенный запрос считает, сколько коробок этой игры сейчас на руках
    protected override string SelectSql => """
        SELECT Id, Title, Genre, MinPlayers, MaxPlayers, PricePerDay, Copies,
               (SELECT COUNT(*) FROM Rentals WHERE GameId = Games.Id AND DateReturned IS NULL) AS CopiesOut
        FROM Games
        ORDER BY Title
        """;

    protected override string InsertSql => """
        INSERT INTO Games (Title, Genre, MinPlayers, MaxPlayers, PricePerDay, Copies)
        VALUES ($title, $genre, $min, $max, $price, $copies)
        """;

    protected override string UpdateSql => """
        UPDATE Games
        SET Title = $title, Genre = $genre, MinPlayers = $min, MaxPlayers = $max,
            PricePerDay = $price, Copies = $copies
        WHERE Id = $id
        """;

    protected override string DuplicateMessage => "Игра с таким названием уже есть.";

    protected override Game Read(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Title = reader.GetString(1),
        Genre = reader.GetString(2),
        MinPlayers = reader.GetInt32(3),
        MaxPlayers = reader.GetInt32(4),
        PricePerDay = reader.GetInt32(5),
        Copies = reader.GetInt32(6),
        CopiesOut = reader.GetInt32(7)
    };

    protected override void FillParameters(SqliteCommand command, Game item)
    {
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$genre", item.Genre);
        command.Parameters.AddWithValue("$min", item.MinPlayers);
        command.Parameters.AddWithValue("$max", item.MaxPlayers);
        command.Parameters.AddWithValue("$price", item.PricePerDay);
        command.Parameters.AddWithValue("$copies", item.Copies);
    }

    protected override void CheckBeforeSave(SqliteConnection connection, SqliteTransaction transaction, Game item)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM Rentals WHERE GameId = $id AND DateReturned IS NULL";
        command.Parameters.AddWithValue("$id", item.Id);
        int copiesOut = Convert.ToInt32(command.ExecuteScalar());
        if (item.Copies < copiesOut)
        {
            throw new UserErrorException($"Коробок не может быть меньше, чем сейчас на руках ({copiesOut}).");
        }
    }

    // Поиск, фильтр по жанру и сортировка.
    // Ищем средствами C#, а не SQL: оператор LIKE в SQLite не умеет сравнивать русские буквы без учёта регистра
    public List<Game> Find(string text, string genre, int sort)
    {
        var found = GetAll()
            .Where(g => genre == AllGenres || g.Genre == genre)
            .Where(g => g.Title.Contains(text.Trim(), StringComparison.CurrentCultureIgnoreCase));

        return (sort switch
        {
            1 => found.OrderBy(g => g.PricePerDay),
            2 => found.OrderByDescending(g => g.CopiesFree),
            _ => found.OrderBy(g => g.Title, StringComparer.CurrentCultureIgnoreCase)
        }).ToList();
    }

    // Список жанров для фильтра
    public List<string> GetGenres()
    {
        return GetAll().Select(g => g.Genre).Distinct().Order().Prepend(AllGenres).ToList();
    }
}
