# Контекст для продолжения работы — практическая работа № 6

> Назначение файла: самодостаточный бриф для новой Chat/OpenCode-сессии.
> Активный проект: `pr6/TailShelter`. Снимок артефактов лежит в `src/pr6`; это не рабочая копия для сборки.

## 1. Задача и вариант

- Практическая работа: **«Привязка данных и списки в .NET MAUI»**.
- Вариант 14: **Приют «Хвост»**, продолжение PR5.
- Внешний вид, окно **1280×720** и светлая тема сохраняются, но обработчики страницы заменяются привязками и командами MVVM.
- Цели проекта: `net11.0-android;net11.0-windows10.0.19041.0`.
- Пакет: `CommunityToolkit.Mvvm` **8.4.2**.

## 2. Где находятся файлы

| Что | Путь относительно корня `CSharp-workspaces` |
|---|---|
| Активный проект | `pr6/TailShelter/TailShelter.csproj` |
| Страница | `pr6/TailShelter/Pages/V14Page.xaml` |
| Код страницы | `pr6/TailShelter/Pages/V14Page.xaml.cs` |
| ViewModel | `pr6/TailShelter/ViewModels/V14ViewModel.cs` |
| Модель и 12 записей | `pr6/TailShelter/Models/PetData.cs` |
| Окно и тема | `pr6/TailShelter/App.xaml.cs` |
| Снимок исходников и документов | `src/pr6/` |
| Извлечённые требования и макет | `src/references/pr6/` |
| Временный ViewModel-check | `src/checks/vm-check/` |
| Логи чистых сборок | `src/logs/pr6-*.log` |

Исходные вложения остаются в `pr6/`: DOCX с методичкой и макетом, ZIP с вариантом.

## 3. Требования к архитектуре

- Папки `Models`, `ViewModels`, `Pages` присутствуют.
- `V14ViewModel` наследуется от `ObservableObject` и является `partial`.
- Изменяемые свойства объявляются с `[ObservableProperty]`; команды — методами с `[RelayCommand]`.
- Страница и каждый `DataTemplate` имеют `x:DataType`.
- `V14Page.xaml.cs` содержит только `InitializeComponent()` и `BindingContext = new V14ViewModel()`; обработчиков событий в странице нет.
- `Items` — `ObservableCollection<Pet>` с 12 исходными записями; `Featured` — первые три записи.

## 4. Что должно работать

- Вкладки связаны через `IsVisible` и `IsChecked` с `x:Reference`, без обработчика.
- Карточки первого раздела — горизонтальный `CollectionView` с `DataTemplate` и данными `Featured`.
- `ImageButton` вызывают `IconCommand` с `CommandParameter`.
- Форма хранит значения в свойствах ViewModel. `[NotifyCanExecuteChangedFor(nameof(SubmitCommand))]` обновляет доступность кнопки при изменении `Name`.
- `SubmitCommand` увеличивает счётчик и формирует `ResultText` через точку с запятой. Дата — `dd.MM.yyyy`, время — `HH:mm`.
- `Picker` связан с `PickerOptions` и `PickerChoice`; изменение вызывает `OnPickerChoiceChanged`.
- `SearchCommand` ищет по имени без учёта регистра и устанавливает `Selected`.
- Список показывает все `Items` через шаблон с фото, названием, возрастом и весом; выбор строки обновляет `SelectedText`.
- `SwipeView` содержит `SwipeItem` «Убрать». Команда берётся через `RelativeSource AncestorType`, а параметром передаётся вся запись `Pet`.
- `ProgressBar` и Label показывают долю вакцинированных: изначально **7 из 12**; после удаления одной привитой записи ожидается **6 из 11**.
- `CheckBox` связан с `Subscribed`; `[NotifyPropertyChangedFor(nameof(NewsText))]` обновляет текст подписки.
- `Slider` через `x:Reference` меняет размер описания и форматирует число с `StringFormat='{0:F0}'`.

## 5. Команды из корня workspace

```powershell
# Windows
dotnet build pr6/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0 -t:Rebuild

dotnet run --project pr6/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0

# Android
dotnet build pr6/TailShelter/TailShelter.csproj -f net11.0-android -t:Rebuild
```

Android package name: `com.companyname.tailshelter`. PR5 и PR6 используют один package name, поэтому при проверке нужно явно переустанавливать нужный APK и фиксировать, какая версия установлена.

## 6. Статус и известные риски

- Ранее были частично проверены Windows: вкладки, карточки, `Picker`, поиск, выбор строки, `IconCommand`, `CanExecute`, форма, подписка и `Slider`.
- Временный ViewModel-check прошёл: удаление даёт 11 записей и `6 из 11`; результат — `ViewModel checks passed.` Исходник check сохранён в `src/checks/vm-check/`.
- Ранее были получены Windows- и Android-сборки без ошибок; финальные чистые логи сохраняются в `src/logs/`.
- **Не подтверждено финальной проверкой:** полный Windows-сценарий свайпа, точные привязки nullable `FormDate`/`FormTime`, успешный Android-запуск.
- Ранее на Android встречалась ошибка: `Could not load file or assembly '.../System.Private.CoreLib.dll'. The system cannot find the file specified.` Нужны свежие `adb`/logcat-данные, а не assumption об исправлении.
- `SwipeView` на Windows поддерживает сенсорный ввод, но обычная мышь может только выбирать строку. Нельзя делать вывод о свайпе только по `mouse drag`.

## 7. Что сделать в новой сессии

1. Прочитать этот файл и активные исходники в `pr6/TailShelter`.
2. Проверить свежие логи в `src/logs/` и требования в `src/references/pr6/`.
3. При необходимости исправить поведение с regression-check, затем пересобрать обе цели.
4. Проверить Windows GUI через CUA Driver, особенно `SwipeView`, `RemoveCommand` и пересчёт доли.
5. Установить signed APK на эмулятор, проверить запуск, touch-свайп и основные контролы.
6. Сохранить результаты в `src/` и не перезаписывать чужие изменения.

## 8. Полезные ссылки

- .NET MAUI: https://learn.microsoft.com/en-us/dotnet/maui/
- CommunityToolkit.Mvvm: https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/
- SwipeView: https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/swipeview
- Android Emulator: https://developer.android.com/studio/run/emulator
- CUA Driver: https://cua.ai/docs/cua-driver/quickstart
