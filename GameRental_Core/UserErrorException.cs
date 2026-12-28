using System;

namespace GameRental_Core;

// Ошибка, которую может исправить сам пользователь: пустое поле, повтор телефона и т. п.
// Окна ловят только её и показывают текст, а настоящие ошибки программы не прячут
public class UserErrorException : Exception
{
    public UserErrorException(string message) : base(message)
    {
    }
}
