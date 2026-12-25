using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TailShelter.Models;

namespace TailShelter.ViewModels;

public partial class V14ViewModel : ObservableObject
{
    private int sentCount;

    public V14ViewModel()
    {
        UpdateAvailable();
    }

    public ObservableCollection<Pet> Items { get; } = new(PetData.All);
    public List<Pet> Featured { get; } = PetData.All.Take(3).ToList();
    public DateTime Today { get; } = DateTime.Today;
    public List<string> PickerOptions { get; } = new() { "кошки", "собаки", "другие" };

    [ObservableProperty]
    public partial string SelectedText { get; set; } = "Ничего не выбрано";

    [ObservableProperty]
    public partial Pet? Selected { get; set; }

    [ObservableProperty]
    public partial string? PickerChoice { get; set; }

    [ObservableProperty]
    public partial double AvailableShare { get; set; }

    [ObservableProperty]
    public partial string AvailableText { get; set; } = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial DateTime? FormDate { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial TimeSpan? FormTime { get; set; } = TimeSpan.FromHours(12);

    [ObservableProperty]
    public partial string FormComment { get; set; } = "";

    [ObservableProperty]
    public partial object FormOption { get; set; } = "Есть питомцы";

    [ObservableProperty]
    public partial string SentText { get; set; } = "Отправлено: 0";

    [ObservableProperty]
    public partial string ResultText { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NewsText))]
    public partial bool Subscribed { get; set; }

    public string NewsText => Subscribed ? "Подписка оформлена" : "Вы не подписаны";

    [ObservableProperty]
    public partial string Query { get; set; } = "";

    [ObservableProperty]
    public partial string IconText { get; set; } = "Выберите: кошки, собаки, другие";

    partial void OnSelectedChanged(Pet? value)
    {
        SelectedText = value is null ? "Ничего не выбрано" : $"Выбрано: {value.Name}";
    }

    partial void OnPickerChoiceChanged(string? value)
    {
        SelectedText = value is null ? "Ничего не выбрано" : $"Вид: {value}";
    }

    [RelayCommand]
    private void Remove(Pet pet)
    {
        Items.Remove(pet);
        if (Selected == pet)
            Selected = null;
        UpdateAvailable();
    }

    [RelayCommand]
    private void Search()
    {
        string query = Query;
        Pet? found = Items.FirstOrDefault(pet =>
            pet.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        Selected = found;
        SelectedText = found is null ? "Ничего не найдено" : $"Выбрано: {found.Name}";
    }

    [RelayCommand]
    private void Icon(string name) => IconText = $"Выбрано: {name}";

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void Submit()
    {
        sentCount++;
        SentText = $"Отправлено: {sentCount}";

        string date = FormDate?.ToString("dd.MM.yyyy") ?? "";
        string time = FormTime?.ToString(@"hh\:mm") ?? "";
        string comment = string.IsNullOrWhiteSpace(FormComment) ? "нет" : FormComment.Trim();
        ResultText =
            $"Имя: {Name}; Дата визита: {date}; Время: {time}; " +
            $"О себе: {comment}; Опыт: {FormOption}";
    }

    private bool CanSubmit() => !string.IsNullOrWhiteSpace(Name);

    private void UpdateAvailable()
    {
        int total = Items.Count;
        int vaccinated = Items.Count(pet => pet.IsVaccinated);
        AvailableShare = total == 0 ? 0 : (double)vaccinated / total;
        AvailableText = $"{vaccinated} из {total}";
    }
}
