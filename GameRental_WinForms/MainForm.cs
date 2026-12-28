using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_WinForms;

// Главное окно: три таблицы и кнопки. Все действия с базой выполняют хранилища из GameRental_Core
public partial class MainForm : Form
{
    private readonly Database _db;
    private bool _loading = true; // пока заполняем списки, фильтры не должны срабатывать

    public MainForm(Database db)
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        _db = db;

        gameSort.Items.AddRange(GameRepository.SortNames);
        gameSort.SelectedIndex = 0;
        rentalFilter.Items.AddRange(RentalRepository.FilterNames);
        rentalFilter.SelectedIndex = 0;
    }

    // Базу читаем, когда окно уже на экране: тогда об ошибке можно сообщить
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Try(RefreshAll);
    }

    // ---------- Показ данных ----------

    private void RefreshAll()
    {
        _loading = true;
        string genre = gameGenre.SelectedItem as string ?? GameRepository.AllGenres;
        var genres = _db.Games.GetGenres();
        gameGenre.DataSource = genres;
        gameGenre.SelectedItem = genres.Contains(genre) ? genre : GameRepository.AllGenres;
        _loading = false;

        ShowGames();
        ShowClients();
        ShowRentals();

        var rentals = _db.Rentals.GetAll();
        statusLabel.Text = $"На руках: {rentals.Count(r => !r.IsReturned)}, " +
                           $"просрочено: {rentals.Count(r => r.DaysOverdue > 0)}. База: {_db.FileName}";
    }

    private void ShowGames()
    {
        string genre = gameGenre.SelectedItem as string ?? GameRepository.AllGenres;
        gamesGrid.DataSource = _db.Games.Find(gameSearch.Text, genre, gameSort.SelectedIndex);
    }

    private void ShowClients()
    {
        clientsGrid.DataSource = _db.Clients.Find(clientSearch.Text);
    }

    private void ShowRentals()
    {
        rentalsGrid.DataSource = _db.Rentals.Find(rentalSearch.Text, rentalFilter.SelectedIndex);
    }

    private void GameFilter_Changed(object? sender, EventArgs e)
    {
        if (!_loading) Try(ShowGames);
    }

    private void ClientFilter_Changed(object? sender, EventArgs e)
    {
        if (!_loading) Try(ShowClients);
    }

    private void RentalFilter_Changed(object? sender, EventArgs e)
    {
        if (!_loading) Try(ShowRentals);
    }

    // ---------- Игры ----------

    private void AddGame_Click(object? sender, EventArgs e)
    {
        OpenDialog(new GameForm(_db, new Game()));
    }

    private void EditGame_Click(object? sender, EventArgs e)
    {
        if (Selected<Game>(gamesGrid) is { } game) OpenDialog(new GameForm(_db, game));
    }

    private void DeleteGame_Click(object? sender, EventArgs e)
    {
        DeleteSelected(gamesGrid, _db.Games);
    }

    // ---------- Клиенты ----------

    private void AddClient_Click(object? sender, EventArgs e)
    {
        OpenDialog(new ClientForm(_db, new Client()));
    }

    private void EditClient_Click(object? sender, EventArgs e)
    {
        if (Selected<Client>(clientsGrid) is { } client) OpenDialog(new ClientForm(_db, client));
    }

    private void DeleteClient_Click(object? sender, EventArgs e)
    {
        DeleteSelected(clientsGrid, _db.Clients);
    }

    // ---------- Прокат ----------

    private void AddRental_Click(object? sender, EventArgs e)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        OpenDialog(new RentalForm(_db, new Rental { DateOut = today, DatePlanned = today.AddDays(3) }));
    }

    private void EditRental_Click(object? sender, EventArgs e)
    {
        if (Selected<Rental>(rentalsGrid) is { } rental) OpenDialog(new RentalForm(_db, rental));
    }

    private void ReturnRental_Click(object? sender, EventArgs e)
    {
        if (Selected<Rental>(rentalsGrid) is not { } rental) return;
        if (!Try(() => _db.Rentals.Return(rental))) return;

        Try(RefreshAll);
        ShowMessage($"Игра «{rental.GameTitle}» возвращена.\nК оплате: {rental.Total} тг.");
    }

    private void DeleteRental_Click(object? sender, EventArgs e)
    {
        DeleteSelected(rentalsGrid, _db.Rentals);
    }

    private void Reports_Click(object? sender, EventArgs e)
    {
        using var form = new ReportForm(_db);
        form.ShowDialog(this);
    }

    // ---------- Общее для всех таблиц ----------

    // Выбранная строка таблицы; если ничего не выбрано – подсказка
    private T? Selected<T>(DataGridView grid) where T : Entity
    {
        if (grid.CurrentRow?.DataBoundItem is T item) return item;

        ShowMessage("Сначала выберите строку в таблице.");
        return null;
    }

    // Показывает окно записи и обновляет таблицы после его закрытия
    private void OpenDialog(Form form)
    {
        using (form)
        {
            form.ShowDialog(this);
        }
        Try(RefreshAll);
    }

    // Один метод удаляет и игру, и клиента, и выдачу: у всех есть Caption и Id
    private void DeleteSelected<T>(DataGridView grid, IRepository<T> repository) where T : Entity
    {
        if (Selected<T>(grid) is not { } item) return;

        var answer = MessageBox.Show(this, $"Удалить запись?\n\n{item.Caption}", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        Try(() => repository.Delete(item.Id));
        Try(RefreshAll);
    }

    // Выполняет действие, а об ошибке сообщает в окне. Возвращает true, если всё получилось
    private bool Try(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (UserErrorException ex)
        {
            ShowMessage(ex.Message);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
        {
            ShowMessage("Ошибка базы данных: " + ex.Message);
        }
        return false;
    }

    private void ShowMessage(string text)
    {
        MessageBox.Show(this, text, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
