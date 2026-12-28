using System;
using System.Windows.Forms;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_WinForms;

// Окно игры: новой (Id = 0) или уже записанной в базу
public partial class GameForm : Form
{
    private readonly Database _db;
    private readonly Game _game;

    public GameForm(Database db, Game game)
    {
        InitializeComponent();
        _db = db;
        _game = game;

        Text = game.Id == 0 ? "Новая игра" : "Изменение игры";
        titleBox.Text = game.Title;
        genreBox.Text = game.Genre;
        minPlayersBox.Value = game.MinPlayers;
        maxPlayersBox.Value = game.MaxPlayers;
        priceBox.Value = game.PricePerDay;
        copiesBox.Value = game.Copies;
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        _game.Title = titleBox.Text;
        _game.Genre = genreBox.Text;
        _game.MinPlayers = (int)minPlayersBox.Value;
        _game.MaxPlayers = (int)maxPlayersBox.Value;
        _game.PricePerDay = (int)priceBox.Value;
        _game.Copies = (int)copiesBox.Value;

        try
        {
            if (_game.Id == 0) _db.Games.Add(_game);
            else _db.Games.Update(_game);
            Close();
        }
        catch (UserErrorException ex)
        {
            errorLabel.Text = ex.Message; // окно остаётся открытым, ввод не теряется
        }
    }
}
