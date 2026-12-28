using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace GameRental_Avalonia;

// Окно сообщения: в Avalonia нет готового MessageBox, поэтому делаем своё
public partial class MessageWindow : Window
{
    public MessageWindow() : this("")
    {
    }

    public MessageWindow(string text, bool isQuestion = false)
    {
        InitializeComponent();
        MessageText.Text = text;
        CancelButton.IsVisible = isQuestion;
        OkButton.IsCancel = !isQuestion; // сообщение с одной кнопкой закрывается и клавишей Esc
        if (isQuestion) OkButton.Content = "Да";
    }

    // Сообщение с одной кнопкой
    public static Task ShowAsync(Window owner, string text) => new MessageWindow(text).ShowDialog(owner);

    // Вопрос: true – пользователь согласился
    public static Task<bool> AskAsync(Window owner, string text)
        => new MessageWindow(text, isQuestion: true).ShowDialog<bool>(owner);

    private void Ok_Click(object? sender, RoutedEventArgs e) => Close(true);

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
