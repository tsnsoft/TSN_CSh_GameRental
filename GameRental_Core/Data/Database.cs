using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace GameRental_Core.Data;

// Файл базы данных: где лежит, как открыть, какие в нём таблицы
public class Database
{
    public string FileName { get; }

    public GameRepository Games { get; }
    public ClientRepository Clients { get; }
    public RentalRepository Rentals { get; }

    private readonly string _connectionString;

    // По умолчанию база лежит рядом с программой, в файле gamerental.db
    public Database(string? fileName = null)
    {
        FileName = fileName ?? Path.Combine(AppContext.BaseDirectory, "gamerental.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = FileName,
            ForeignKeys = true // без этого SQLite не проверяет связи между таблицами
        }.ToString();

        Games = new GameRepository(this);
        Clients = new ClientRepository(this);
        Rentals = new RentalRepository(this);
    }

    // Новое открытое соединение. Вызывать через using: тогда оно закроется само
    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    // Создаёт таблицы, если их ещё нет. В новую базу добавляет примеры записей
    public void Prepare()
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        using var check = connection.CreateCommand();
        check.Transaction = transaction;
        check.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Rentals'";
        bool isNew = Convert.ToInt32(check.ExecuteScalar()) == 0;

        if (isNew)
        {
            using var create = connection.CreateCommand();
            create.Transaction = transaction;
            create.CommandText = CreateTablesSql;
            create.ExecuteNonQuery();
            SampleData.Fill(connection, transaction);
        }

        transaction.Commit(); // если выше случилась ошибка, база останется прежней
    }

    private const string CreateTablesSql = """
        CREATE TABLE Games (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            Title       TEXT    NOT NULL UNIQUE,
            Genre       TEXT    NOT NULL,
            MinPlayers  INTEGER NOT NULL CHECK (MinPlayers >= 1),
            MaxPlayers  INTEGER NOT NULL CHECK (MaxPlayers >= MinPlayers),
            PricePerDay INTEGER NOT NULL CHECK (PricePerDay > 0),
            Copies      INTEGER NOT NULL CHECK (Copies >= 1)
        );

        CREATE TABLE Clients (
            Id       INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            Phone    TEXT NOT NULL UNIQUE
        );

        -- Rentals связана с двумя таблицами: удалить игру или клиента, у которых есть выдачи, нельзя
        CREATE TABLE Rentals (
            Id           INTEGER PRIMARY KEY AUTOINCREMENT,
            GameId       INTEGER NOT NULL REFERENCES Games (Id)   ON DELETE RESTRICT,
            ClientId     INTEGER NOT NULL REFERENCES Clients (Id) ON DELETE RESTRICT,
            DateOut      TEXT    NOT NULL, -- даты хранятся как 2027-02-12: такие строки верно сортируются
            DatePlanned  TEXT    NOT NULL,
            DateReturned TEXT,             -- пусто, пока игра на руках
            PricePerDay  INTEGER NOT NULL
        );

        CREATE INDEX IX_Rentals_GameId   ON Rentals (GameId);
        CREATE INDEX IX_Rentals_ClientId ON Rentals (ClientId);
        """;
}
