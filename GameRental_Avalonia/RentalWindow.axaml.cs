using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_Avalonia;

// Окно выдачи: какую игру, кому и до какого числа
public partial class RentalWindow : Window
{
    private readonly Database _db;
    private readonly Rental _rental;

    public RentalWindow() : this(new Database(), new Rental())
    {
    }

    public RentalWindow(Database db, Rental rental)
    {
        InitializeComponent();
        _db = db;
        _rental = rental;

        Title = rental.Id == 0 ? "Новая выдача" : "Изменение выдачи";

        // В списке свободные игры и та, что уже выбрана
        var games = db.Games.GetAll().Where(g => g.CopiesFree > 0 || g.Id == rental.GameId).ToList();
        var clients = db.Clients.GetAll();
        GameBox.ItemsSource = games;
        ClientBox.ItemsSource = clients;
        GameBox.SelectedItem = games.FirstOrDefault(g => g.Id == rental.GameId);
        ClientBox.SelectedItem = clients.FirstOrDefault(c => c.Id == rental.ClientId);

        DateOutBox.SelectedDate = ToDateTime(rental.DateOut);
        DatePlannedBox.SelectedDate = ToDateTime(rental.DatePlanned);
        if (rental.DateReturned is { } returned) DateReturnedBox.SelectedDate = ToDateTime(returned);
        ReturnedLabel.IsVisible = DateReturnedBox.IsVisible = rental.IsReturned;
    }

    private void GameBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        PriceText.Text = GameBox.SelectedItem is Game game ? $"Цена: {PriceFor(game)} тг в сутки" : "";
    }

    // Пока игру не сменили, действует цена на день выдачи
    private int PriceFor(Game game) => game.Id == _rental.GameId ? _rental.PricePerDay : game.PricePerDay;

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (GameBox.SelectedItem is not Game game) throw new UserErrorException("Выберите игру.");
            if (ClientBox.SelectedItem is not Client client) throw new UserErrorException("Выберите клиента.");

            // Собираем новую запись, а прежнюю не трогаем: при ошибке она останется правильной
            var changed = new Rental
            {
                Id = _rental.Id,
                GameId = game.Id,
                ClientId = client.Id,
                PricePerDay = PriceFor(game),
                DateOut = ToDateOnly(DateOutBox.SelectedDate, "Укажите дату выдачи."),
                DatePlanned = ToDateOnly(DatePlannedBox.SelectedDate, "Укажите, когда вернуть игру."),
                DateReturned = _rental.IsReturned
                    ? ToDateOnly(DateReturnedBox.SelectedDate, "Укажите дату возврата.")
                    : null
            };

            if (changed.Id == 0) _db.Rentals.Add(changed);
            else _db.Rentals.Update(changed);
            Close();
        }
        catch (UserErrorException ex)
        {
            ErrorText.Text = ex.Message;
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();

    // Календарь работает с DateTime, а в записи хранится дата без времени – DateOnly
    private static DateTime ToDateTime(DateOnly date) => date.ToDateTime(TimeOnly.MinValue);

    private static DateOnly ToDateOnly(DateTime? date, string error)
        => date is { } value ? DateOnly.FromDateTime(value) : throw new UserErrorException(error);
}
