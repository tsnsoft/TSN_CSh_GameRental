namespace GameRental_Core.Models;

// Настольная игра
public class Game : Entity
{
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int MinPlayers { get; set; } = 2;
    public int MaxPlayers { get; set; } = 4;
    public int PricePerDay { get; set; } = 500; // тенге за сутки
    public int Copies { get; set; } = 1;        // сколько коробок есть всего

    public int CopiesOut { get; set; }          // сколько на руках, считает база
    public int CopiesFree => Copies - CopiesOut;

    public string Players => MinPlayers == MaxPlayers ? $"{MinPlayers}" : $"{MinPlayers}–{MaxPlayers}";

    public override string Caption => Title;

    public override void Validate()
    {
        Title = Title.Trim();
        Genre = Genre.Trim();

        if (Title.Length == 0) throw new UserErrorException("Введите название игры.");
        if (Genre.Length == 0) throw new UserErrorException("Введите жанр игры.");
        if (MinPlayers < 1) throw new UserErrorException("Игроков должно быть не меньше одного.");
        if (MaxPlayers < MinPlayers) throw new UserErrorException("Наибольшее число игроков меньше наименьшего.");
        if (PricePerDay <= 0) throw new UserErrorException("Цена должна быть больше нуля.");
        if (Copies < 1) throw new UserErrorException("Нужна хотя бы одна коробка.");
    }
}
