using System;
using System.Windows.Forms;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_WinForms;

// Окно клиента: нового (Id = 0) или уже записанного в базу
public partial class ClientForm : Form
{
    private readonly Database _db;
    private readonly Client _client;

    public ClientForm(Database db, Client client)
    {
        InitializeComponent();
        _db = db;
        _client = client;

        Text = client.Id == 0 ? "Новый клиент" : "Изменение клиента";
        nameBox.Text = client.FullName;
        phoneBox.Text = client.Phone;
    }

    private void Save_Click(object? sender, EventArgs e)
    {
        _client.FullName = nameBox.Text;
        _client.Phone = phoneBox.Text;

        try
        {
            if (_client.Id == 0) _db.Clients.Add(_client);
            else _db.Clients.Update(_client);
            Close();
        }
        catch (UserErrorException ex)
        {
            errorLabel.Text = ex.Message;
        }
    }
}
