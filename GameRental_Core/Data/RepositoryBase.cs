using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using GameRental_Core.Models;

namespace GameRental_Core.Data;

// Общая часть всех хранилищ. Наследник задаёт только свой SQL и перевод строки таблицы в объект
public abstract class RepositoryBase<T> : IRepository<T> where T : Entity
{
    private const int ConstraintError = 19;        // SQLITE_CONSTRAINT: нарушено правило таблицы
    private const int ForeignKeyError = 787;       // SQLITE_CONSTRAINT_FOREIGNKEY
    private const int TriggerError = 1811;         // SQLITE_CONSTRAINT_TRIGGER: так отвечает ON DELETE RESTRICT

    protected Database Db { get; }

    protected RepositoryBase(Database db)
    {
        Db = db;
    }

    protected abstract string TableName { get; }
    protected abstract string SelectSql { get; }
    protected abstract string InsertSql { get; }
    protected abstract string UpdateSql { get; }

    protected abstract T Read(SqliteDataReader reader);
    protected abstract void FillParameters(SqliteCommand command, T item);

    // Текст ошибки, если такая запись уже есть
    protected abstract string DuplicateMessage { get; }

    // Дополнительные проверки, для которых нужно заглянуть в базу. По умолчанию их нет
    protected virtual void CheckBeforeSave(SqliteConnection connection, SqliteTransaction transaction, T item)
    {
    }

    public List<T> GetAll()
    {
        using var connection = Db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = SelectSql;

        var items = new List<T>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(Read(reader));
        }
        return items;
    }

    public void Add(T item)
    {
        Save(item, InsertSql + "; SELECT last_insert_rowid();", isNew: true);
    }

    public void Update(T item)
    {
        Save(item, UpdateSql, isNew: false);
    }

    public void Delete(int id)
    {
        using var connection = Db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {TableName} WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode is ForeignKeyError or TriggerError)
        {
            throw new UserErrorException("Удалить нельзя: по этой записи есть выдачи.");
        }
    }

    // Проверка и запись идут одной транзакцией: между ними никто не успеет изменить базу
    private void Save(T item, string sql, bool isNew)
    {
        item.Validate();

        using var connection = Db.Open();
        using var transaction = connection.BeginTransaction();
        CheckBeforeSave(connection, transaction, item);

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", item.Id);
        FillParameters(command, item); // значения идут параметрами, а не склейкой строк: защита от SQL-инъекций
        try
        {
            if (isNew)
            {
                item.Id = System.Convert.ToInt32(command.ExecuteScalar());
            }
            else if (command.ExecuteNonQuery() == 0)
            {
                throw new UserErrorException("Запись не найдена: возможно, её уже удалили.");
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ConstraintError)
        {
            throw new UserErrorException(DuplicateMessage);
        }
        transaction.Commit();
    }
}
