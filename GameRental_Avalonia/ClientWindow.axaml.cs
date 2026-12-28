using Avalonia.Controls;
using Avalonia.Interactivity;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_Avalonia;

// Окно клиента: нового (Id = 0) или уже записанного в базу
public partial class ClientWindow : Window
{
    private readonly Database _db;
    private readonly Client _client;

    public ClientWindow() : this(new Database(), new Client())
    {
    }

    public ClientWindow(Database db, Client client)
    {
        InitializeComponent();
        _db = db;
        _client = client;

        Title = client.Id == 0 ? "Новый клиент" : "Изменение клиента";
        NameBox.Text = client.FullName;
        PhoneBox.Text = client.Phone;
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        _client.FullName = NameBox.Text ?? "";
        _client.Phone = PhoneBox.Text ?? "";

        try
        {
            if (_client.Id == 0) _db.Clients.Add(_client);
            else _db.Clients.Update(_client);
            Close();
        }
        catch (UserErrorException ex)
        {
            ErrorText.Text = ex.Message;
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close();
}
