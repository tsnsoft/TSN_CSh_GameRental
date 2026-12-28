using System;
using System.Linq;
using System.Windows.Forms;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_WinForms;

// Окно выдачи: какую игру, кому и до какого числа
public partial class RentalForm : Form
{
    private readonly Database _db;
    private readonly Rental _rental;

    public RentalForm(Database db, Rental rental)
    {
        InitializeComponent();
        _db = db;
        _rental = rental;

        Text = rental.Id == 0 ? "Новая выдача" : "Изменение выдачи";

        // В списке свободные игры и та, что уже выбрана
        var games = db.Games.GetAll().Where(g => g.CopiesFree > 0 || g.Id == rental.GameId).ToList();
        var clients = db.Clients.GetAll();
        gameBox.Items.AddRange(games.ToArray());
        clientBox.Items.AddRange(clients.ToArray());
        gameBox.SelectedItem = games.FirstOrDefault(g => g.Id == rental.GameId);
        clientBox.SelectedItem = clients.FirstOrDefault(c => c.Id == rental.ClientId);

        dateOutBox.Value = ToDateTime(rental.DateOut);
        datePlannedBox.Value = ToDateTime(rental.DatePlanned);
        if (rental.DateReturned is { } returned) dateReturnedBox.Value = ToDateTime(returned);

        // Дату возврата видно, только если игру уже вернули
        dateReturnedLabel.Visible = dateReturnedBox.Visible = rental.IsReturned;
    }

    private void GameBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        priceLabel.Text = gameBox.SelectedItem is Game game ? $"Цена: {PriceFor(game)} тг в сутки" : "";
    }

    // Пока игру не сменили, действует цена на день выдачи
    private int PriceFor(Game game) => game.Id == _rental.GameId ? _rental.PricePerDay : game.PricePerDay;

    private void Save_Click(object? sender, EventArgs e)
    {
        try
        {
            if (gameBox.SelectedItem is not Game game) throw new UserErrorException("Выберите игру.");
            if (clientBox.SelectedItem is not Client client) throw new UserErrorException("Выберите клиента.");

            // Собираем новую запись, а прежнюю не трогаем: при ошибке она останется правильной
            var changed = new Rental
            {
                Id = _rental.Id,
                GameId = game.Id,
                ClientId = client.Id,
                PricePerDay = PriceFor(game),
                DateOut = DateOnly.FromDateTime(dateOutBox.Value),
                DatePlanned = DateOnly.FromDateTime(datePlannedBox.Value),
                DateReturned = _rental.IsReturned ? DateOnly.FromDateTime(dateReturnedBox.Value) : null
            };

            if (changed.Id == 0) _db.Rentals.Add(changed);
            else _db.Rentals.Update(changed);
            Close();
        }
        catch (UserErrorException ex)
        {
            errorLabel.Text = ex.Message;
        }
    }

    // Календарь работает с DateTime, а в записи хранится дата без времени – DateOnly
    private static DateTime ToDateTime(DateOnly date) => date.ToDateTime(TimeOnly.MinValue);
}
