using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GameRental_Core;
using GameRental_Core.Data;
using GameRental_Core.Models;

namespace GameRental_Avalonia;

// Главное окно: три таблицы и кнопки. Все действия с базой выполняют хранилища из GameRental_Core
public partial class MainWindow : Window
{
    private readonly Database _db;
    private bool _loading = true; // пока заполняем списки, фильтры не должны срабатывать

    // Этот конструктор нужен только просмотру окна в редакторе
    public MainWindow() : this(new Database())
    {
    }

    public MainWindow(Database db)
    {
        InitializeComponent();
        _db = db;

        GameSort.ItemsSource = GameRepository.SortNames;
        GameSort.SelectedIndex = 0;
        RentalFilter.ItemsSource = RentalRepository.FilterNames;
        RentalFilter.SelectedIndex = 0;

        // Базу читаем, когда окно уже открыто: тогда об ошибке можно сообщить
        Opened += async (_, _) => await TryAsync(RefreshAll);
    }

    // ---------- Показ данных ----------

    private void RefreshAll()
    {
        _loading = true;
        string genre = GameGenre.SelectedItem as string ?? GameRepository.AllGenres;
        var genres = _db.Games.GetGenres();
        GameGenre.ItemsSource = genres;
        GameGenre.SelectedItem = genres.Contains(genre) ? genre : GameRepository.AllGenres;
        _loading = false;

        ShowGames();
        ShowClients();
        ShowRentals();

        var rentals = _db.Rentals.GetAll();
        StatusText.Text = $"На руках: {rentals.Count(r => !r.IsReturned)}, " +
                          $"просрочено: {rentals.Count(r => r.DaysOverdue > 0)}. База: {_db.FileName}";
    }

    private void ShowGames()
    {
        string genre = GameGenre.SelectedItem as string ?? GameRepository.AllGenres;
        GamesGrid.ItemsSource = _db.Games.Find(GameSearch.Text ?? "", genre, GameSort.SelectedIndex);
    }

    private void ShowClients()
    {
        ClientsGrid.ItemsSource = _db.Clients.Find(ClientSearch.Text ?? "");
    }

    private void ShowRentals()
    {
        RentalsGrid.ItemsSource = _db.Rentals.Find(RentalSearch.Text ?? "", RentalFilter.SelectedIndex);
    }

    private async void GameFilter_Changed(object? sender, RoutedEventArgs e)
    {
        if (!_loading) await TryAsync(ShowGames);
    }

    private async void ClientFilter_Changed(object? sender, RoutedEventArgs e)
    {
        if (!_loading) await TryAsync(ShowClients);
    }

    private async void RentalFilter_Changed(object? sender, RoutedEventArgs e)
    {
        if (!_loading) await TryAsync(ShowRentals);
    }

    // ---------- Игры ----------

    private async void AddGame_Click(object? sender, RoutedEventArgs e)
    {
        await OpenAsync(new GameWindow(_db, new Game()));
    }

    private async void EditGame_Click(object? sender, RoutedEventArgs e)
    {
        if (await SelectedAsync<Game>(GamesGrid) is { } game) await OpenAsync(new GameWindow(_db, game));
    }

    private async void DeleteGame_Click(object? sender, RoutedEventArgs e)
    {
        await DeleteAsync(GamesGrid, _db.Games);
    }

    // ---------- Клиенты ----------

    private async void AddClient_Click(object? sender, RoutedEventArgs e)
    {
        await OpenAsync(new ClientWindow(_db, new Client()));
    }

    private async void EditClient_Click(object? sender, RoutedEventArgs e)
    {
        if (await SelectedAsync<Client>(ClientsGrid) is { } client) await OpenAsync(new ClientWindow(_db, client));
    }

    private async void DeleteClient_Click(object? sender, RoutedEventArgs e)
    {
        await DeleteAsync(ClientsGrid, _db.Clients);
    }

    // ---------- Прокат ----------

    private async void AddRental_Click(object? sender, RoutedEventArgs e)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        await OpenAsync(new RentalWindow(_db, new Rental { DateOut = today, DatePlanned = today.AddDays(3) }));
    }

    private async void EditRental_Click(object? sender, RoutedEventArgs e)
    {
        if (await SelectedAsync<Rental>(RentalsGrid) is { } rental) await OpenAsync(new RentalWindow(_db, rental));
    }

    private async void ReturnRental_Click(object? sender, RoutedEventArgs e)
    {
        if (await SelectedAsync<Rental>(RentalsGrid) is not { } rental) return;

        bool saved = await TryAsync(() => _db.Rentals.Return(rental));
        if (!saved) return;

        await TryAsync(RefreshAll);
        await MessageWindow.ShowAsync(this, $"Игра «{rental.GameTitle}» возвращена.\nК оплате: {rental.Total} тг.");
    }

    private async void DeleteRental_Click(object? sender, RoutedEventArgs e)
    {
        await DeleteAsync(RentalsGrid, _db.Rentals);
    }

    private async void Reports_Click(object? sender, RoutedEventArgs e)
    {
        await new ReportWindow(_db).ShowDialog(this);
    }

    // ---------- Общее для всех таблиц ----------

    // Выбранная строка таблицы; если ничего не выбрано – подсказка
    private async Task<T?> SelectedAsync<T>(DataGrid grid) where T : Entity
    {
        if (grid.SelectedItem is T item) return item;

        await MessageWindow.ShowAsync(this, "Сначала выберите строку в таблице.");
        return null;
    }

    // Показывает окно записи и обновляет таблицы после его закрытия
    private async Task OpenAsync(Window window)
    {
        await window.ShowDialog(this);
        await TryAsync(RefreshAll);
    }

    // Один метод удаляет и игру, и клиента, и выдачу: у всех есть Caption и Id
    private async Task DeleteAsync<T>(DataGrid grid, IRepository<T> repository) where T : Entity
    {
        if (await SelectedAsync<T>(grid) is not { } item) return;
        if (!await MessageWindow.AskAsync(this, $"Удалить запись?\n\n{item.Caption}")) return;

        await TryAsync(() => repository.Delete(item.Id));
        await TryAsync(RefreshAll);
    }

    // Выполняет действие, а об ошибке сообщает в окне. Возвращает true, если всё получилось
    private async Task<bool> TryAsync(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (UserErrorException ex)
        {
            await MessageWindow.ShowAsync(this, ex.Message);
        }
        catch (Microsoft.Data.Sqlite.SqliteException ex)
        {
            await MessageWindow.ShowAsync(this, "Ошибка базы данных: " + ex.Message);
        }
        return false;
    }
}
