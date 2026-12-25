namespace TailShelter;

public partial class MainPage : ContentPage
{
    private int sentCount;

    public MainPage()
    {
        InitializeComponent();
        VisitDate.MinimumDate = DateTime.Today;
        VisitDate.Date = DateTime.Today;
    }

    private void OnTabChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (!e.Value)
            return;

        ShelterSection.IsVisible = Tab1.IsChecked;
        PetsSection.IsVisible = Tab2.IsChecked;
        HelpSection.IsVisible = Tab3.IsChecked;
    }

    private void OnIconClicked(object? sender, EventArgs e)
    {
        string name = (sender as ImageButton)?.AutomationId switch
        {
            "cats" => "кошки",
            "dogs" => "собаки",
            "others" => "другие",
            _ => ""
        };
        IconLabel.Text = $"Выбрано: {name}";
    }

    private void OnPickerChanged(object? sender, EventArgs e)
    {
        SelectedTextLabel.Text = SpeciesPicker.SelectedItem is string species
            ? $"Вид: {species}"
            : "Ничего не выбрано";
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        SelectedTextLabel.Text = PetList.SelectedItem is string selected
            ? $"Выбрано: {selected}"
            : "Ничего не выбрано";
    }

    private void OnSearchChanged(object? sender, TextChangedEventArgs e) => ApplySearch();

    private void OnSearchCompleted(object? sender, EventArgs e) => ApplySearch();

    private void ApplySearch()
    {
        string query = Search.Text ?? "";
        string[] items = (string[])PetList.ItemsSource;
        string? found = items.FirstOrDefault(item =>
            item.Contains(query, StringComparison.OrdinalIgnoreCase));

        PetList.SelectedItem = found;
        if (found is null)
        {
            SelectedTextLabel.Text = "Ничего не найдено";
            return;
        }

        PetList.ScrollTo(found);
        SelectedTextLabel.Text = $"Выбрано: {found}";
    }

    private void OnSubscribeChanged(object? sender, CheckedChangedEventArgs e)
    {
        NewsLabel.Text = SubscribeCheckBox.IsChecked
            ? "Подписка оформлена"
            : "Вы не подписаны";
    }

    private void OnFontSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        DescriptionLabel.FontSize = e.NewValue;
        FontSizeValueLabel.Text = e.NewValue.ToString("F0");
    }

    private async void OnSubmitClicked(object? sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        if (name.Length == 0)
        {
            await DisplayAlertAsync("Ошибка", "Укажите имя", "OK");
            return;
        }

        string comment = string.IsNullOrWhiteSpace(CommentEditor.Text)
            ? "нет"
            : CommentEditor.Text.Trim();
        string experience = HasPetsOption.IsChecked ? "да" : "нет";
        string time = VisitTime.Time.ToString() ?? "";
        if (time.Length > 5)
            time = time.Substring(0, 5);
        string message =
            $"Имя: {name}\n" +
            $"Дата визита: {VisitDate.Date:dd.MM.yyyy}\n" +
            $"Время: {time}\n" +
            $"О себе: {comment}\n" +
            $"Опыт: {experience}";

        await DisplayAlertAsync("Отправить заявку", message, "OK");
        sentCount++;
        SentLabel.Text = $"Отправлено: {sentCount}";
    }
}
