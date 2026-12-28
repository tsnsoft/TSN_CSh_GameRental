using Avalonia.Controls;
using Avalonia.Interactivity;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_Avalonia;

// Окно игры: новой (Id = 0) или уже записанной в базу
public partial class GameWindow : Window
{
    private readonly Database _db;
    private readonly Game _game;

    public GameWindow() : this(new Database(), new Game())
    {
    }

    public GameWindow(Database db, Game game)
    {
        InitializeComponent();
        _db = db;
        _game = game;

        Title = game.Id == 0 ? "Новая игра" : "Изменение игры";
        TitleBox.Text = game.Title;
        GenreBox.Text = game.Genre;
        MinPlayersBox.Value = game.MinPlayers;
        MaxPlayersBox.Value = game.MaxPlayers;
        PriceBox.Value = game.PricePerDay;
        CopiesBox.Value = game.Copies;
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        _game.Title = TitleBox.Text ?? "";
        _game.Genre = GenreBox.Text ?? "";
        _game.MinPlayers = (int)(MinPlayersBox.Value ?? 0); // стёртое поле даёт null, проверка сообщит об ошибке
        _game.MaxPlayers = (int)(MaxPlayersBox.Value ?? 0);
        _game.PricePerDay = (int)(PriceBox.Value ?? 0);
        _game.Copies = (int)(CopiesBox.Value ?? 0);

        try
        {
            if (_game.Id == 0) _db.Games.Add(_game);
            else _db.Games.Update(_game);
            Close();
        }
        catch (UserErrorException ex)
        {
            ErrorText.Text = ex.Message; // окно остаётся открытым, ввод не теряется
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
}
