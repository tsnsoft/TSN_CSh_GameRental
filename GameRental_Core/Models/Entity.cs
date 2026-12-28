namespace GameRental_Core.Models;

// Общий предок всех записей базы: у каждой есть номер, подпись и проверка полей
public abstract class Entity
{
    public int Id { get; set; } // 0 – запись ещё не сохранена в базе

    // Короткая подпись для списков и сообщений: у каждого наследника своя
    public abstract string Caption { get; }

    // Проверка полей перед записью в базу. При ошибке бросает UserErrorException
    public abstract void Validate();

    // Благодаря этому запись можно положить прямо в ComboBox: он покажет подпись
    public override string ToString() => Caption;
}
