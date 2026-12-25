# Практическая работа №6 — Приют «Хвост»

Вариант 14, .NET MAUI 11 и CommunityToolkit.Mvvm 8.4.2. Страница переведена на привязки данных и MVVM.

## Запуск под Windows

```powershell
dotnet run --project TailShelter.csproj -f net11.0-windows10.0.19041.0
```

Для Android доступна цель `net11.0-android`.

## Структура

- `Models/PetData.cs` — модель `Pet` и исходные 12 записей.
- `ViewModels/V14ViewModel.cs` — `ObservableObject`, свойства с `[ObservableProperty]` и команды с `[RelayCommand]`.
- `Pages/V14Page.xaml` — привязки, шаблоны карточек и списка, свайп-удаление и `ProgressBar`.
- `Pages/V14Page.xaml.cs` — только инициализация страницы и `BindingContext`.

Проверки из макета: поиск по «мурк», выбор строки, удаление свайпом, выбор вида, отправка формы, подписка на новости и изменение размера текста.
