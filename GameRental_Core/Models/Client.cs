using System.Linq;

namespace GameRental_Core.Models;

// Клиент проката
public class Client : Entity
{
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";

    public int GamesOut { get; set; } // сколько игр сейчас у клиента, считает база

    public override string Caption => $"{FullName}, {Phone}";

    public override void Validate()
    {
        FullName = FullName.Trim();
        if (FullName.Length < 3) throw new UserErrorException("Введите фамилию и имя клиента.");

        Phone = NormalizePhone(Phone);
    }

    // Приводит телефон к одному виду: "8 (701) 000-00-01" и "+7 701 000 00 01" – один и тот же номер
    public static string NormalizePhone(string text)
    {
        string digits = new string(text.Where(char.IsAsciiDigit).ToArray());

        if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
        {
            digits = digits.Substring(1);
        }
        if (digits.Length != 10)
        {
            throw new UserErrorException("В телефоне должно быть 11 цифр, например +7 701 000 00 01.");
        }
        return $"+7 {digits[..3]} {digits[3..6]} {digits[6..8]} {digits[8..]}";
    }
}
