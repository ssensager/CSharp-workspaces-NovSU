# PR5 и PR6 — приют «Хвост»

> **Вариант 14.** Две практические работы по .NET MAUI: сначала интерфейс и обработчики событий, затем привязки данных, списки и MVVM. Отчёт рассчитан на чтение без предварительных знаний MAUI.

## 1. Как запустить проект

Команды ниже выполняются из корня репозитория `CSharp-workspaces`. Для сборки нужен .NET SDK 11. Для Visual Studio нужна нагрузка **«Разработка с помощью .NET Multi-Platform App UI»**; для Android также нужны Android SDK и запущенный эмулятор.

### Windows: обычное desktop-приложение

Запуск PR5:

```powershell
dotnet run --project pr5/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0
```

Запуск PR6:

```powershell
dotnet run --project pr6/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0
```

Если нужна именно чистая сборка без запуска:

```powershell
dotnet build pr5/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0 -t:Rebuild
dotnet build pr6/TailShelter/TailShelter.csproj -f net11.0-windows10.0.19041.0 -t:Rebuild
```

На Windows приложение создаёт окно **1280×720** с заголовком «Приют „Хвост“» и светлой темой.

### Android: эмулятор или подключённый телефон

Сначала проверьте, что эмулятор виден:

```powershell
$adb = "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe"
& $adb devices
```

Если путь к `adb.exe` другой, замените переменную `$adb` на свой путь. Затем соберите и установите нужную версию.

PR5:

```powershell
dotnet build pr5/TailShelter/TailShelter.csproj -f net11.0-android
& $adb install -r "pr5/TailShelter/bin/Debug/net11.0-android/com.companyname.tailshelter-Signed.apk"
& $adb shell am start -n "com.companyname.tailshelter/crc64c8091761609329aa.MainActivity"
```

PR6:

```powershell
dotnet build pr6/TailShelter/TailShelter.csproj -f net11.0-android
& $adb install -r "pr6/TailShelter/bin/Debug/net11.0-android/com.companyname.tailshelter-Signed.apk"
& $adb shell am start -n "com.companyname.tailshelter/crc64c8091761609329aa.MainActivity"
```

Если Activity не запускается командой `am start`, приложение можно запустить через пакет:

```powershell
& $adb shell monkey -p com.companyname.tailshelter 1
```

> **Важно:** PR5 и PR6 используют один Android package name — `com.companyname.tailshelter`. Поэтому установка одного APK заменяет другой. Перед повторной проверкой нужно явно переустанавливать нужную версию.

### Запуск из Visual Studio

1. Откройте `pr5/TailShelter/TailShelter.csproj` или `pr6/TailShelter/TailShelter.csproj`.
2. Выберите цель: Windows для desktop-запуска или Android emulator/подключённое устройство.
3. Нажмите **F5**.

---

## 2. Что представляет собой проект

Это два последовательных состояния одного приложения «Приют „Хвост“».

| Работа | Что изучаем | Как устроено |
|---|---|---|
| **PR5** — «Элементы интерфейса и контейнеры .NET MAUI» | Разметка экрана, контейнеры, статический список и события | XAML описывает страницу, а `MainPage.xaml.cs` реагирует на события пользователя |
| **PR6** — «Привязка данных и списки в .NET MAUI» | Данные, привязки, шаблоны списков и MVVM | Та же страница получает данные и команды из `V14ViewModel` через `BindingContext` |

### Рабочие файлы

```text
pr5/TailShelter/
├── MainPage.xaml          # разметка и статический x:Array
├── MainPage.xaml.cs       # обработчики событий PR5
├── App.xaml.cs            # тема и размер окна
└── TailShelter.csproj     # цели сборки PR5

pr6/TailShelter/
├── Pages/V14Page.xaml     # разметка с привязками
├── Pages/V14Page.xaml.cs  # только инициализация и BindingContext
├── ViewModels/V14ViewModel.cs
├── Models/PetData.cs      # модель Pet и 12 записей
└── TailShelter.csproj     # цели сборки и CommunityToolkit.Mvvm 8.4.2
```

В `src/` хранятся снимки проектов, исходные DOCX/ZIP, логи сборок и доказательства проверок. Рабочие проекты для сборки находятся в `pr5/` и `pr6/`.

---

## 3. Поэтапно, что мы сделали

### Этап 1. Разобрали задание и макет

Мы прочитали методички PR5/PR6, описание варианта 14 и изображения макета. Были определены три раздела — «Приют», «Питомцы» и «Помочь», форма «Знакомство», список питомцев, подписка, ползунок размера текста, удаление свайпом и индикатор вакцинации.

### Этап 2. Подготовили два независимых проекта

Созданы `pr5/TailShelter` и `pr6/TailShelter`, чтобы сохранить обе стадии работы. В обоих проектах указаны цели:

```xml
<TargetFrameworks>net11.0-android;net11.0-windows10.0.19041.0</TargetFrameworks>
<UseMaui>true</UseMaui>
```

Это позволяет собирать один и тот же код для Windows и Android.

### Этап 3. Собрали интерфейс PR5

На одной странице размещены:

- шапка с картинкой, названием приюта, адресом и рейтингом;
- значок «Новенький» поверх картинки;
- три `RadioButton`-вкладки;
- карточки в `Grid`, теги в `FlexLayout` и `ImageButton`;
- `Picker`, `SearchBar` и `CollectionView` со статическим списком;
- форма с `Entry`, `DatePicker`, `TimePicker`, `Editor` и `RadioButton`;
- подписка через `CheckBox` и изменение текста через `Slider`.

Статический список в PR5 задан в XAML через `x:Array`, как требует задание. Он помещён в ресурсы страницы с ключом `PetItems`.

### Этап 4. Добавили поведение PR5

В `MainPage.xaml.cs` реализованы обработчики:

- переключения разделов;
- поиска и выбора строки;
- выбора `Picker` и кнопок-картинок;
- подписки и ползунка;
- отправки формы.

Пустое имя обрабатывается отдельно: показывается alert «Укажите имя». При успешной отправке формируется сообщение и увеличивается счётчик «Отправлено: N».

### Этап 5. Исправили адаптивную вёрстку и ошибки сборки

Во время проверок обнаружились проблемы: статический массив вызывал XAML-ошибку, вариант с `OnPlatform` для `Grid.ColumnDefinitions` давал наложение или ошибку WinUI `0xc000027b`, а фиксированная ширина значка обрезала текст «Новенький».

Итоговое решение:

- страница обёрнута в `ScrollView`;
- корневой `StackLayout` меняет ориентацию через `OnPlatform`;
- на Windows колонки имеют фиксированную ширину, на Android элементы идут вертикально;
- значок позиционируется относительно правого верхнего угла и автоматически подбирает размер;
- `AndroidEnableFastDeployment=false` добавлено, чтобы Debug APK содержал необходимые managed assembly.

### Этап 6. Перенесли логику PR6 в MVVM

В PR6 добавлены папки `Models`, `ViewModels` и `Pages`. Класс `V14ViewModel` наследуется от `ObservableObject`, свойства объявлены с `[ObservableProperty]`, а методы команд — с `[RelayCommand]`.

Страница `V14Page.xaml.cs` осталась минимальной: она инициализирует разметку и назначает `BindingContext`. Все обработчики событий из PR5 убраны.

### Этап 7. Подключили привязки, списки и команды

В PR6 реализованы:

- привязки полей формы и элементов управления;
- переключение разделов через `x:Reference`;
- горизонтальные карточки через `CollectionView` и `DataTemplate`;
- поиск по имени;
- удаление записи через `SwipeView` и `RemoveCommand`;
- пересчёт `ProgressBar` и подписи «N из M»;
- команды `SubmitCommand`, `SearchCommand`, `IconCommand` и `RemoveCommand`.

### Этап 8. Проверили сборки и сценарии

Финальные чистые сборки PR5 и PR6 для Windows и Android прошли с **0 ошибками и 0 предупреждениями**. После финальной правки значка сборки были повторены. Для проверки сохранены скриншоты, XML-состояния интерфейса, логи и результат ViewModel-check.

---

## 4. Поэтапная демонстрация проекта

Демонстрация имеет смысл: одна и та же страница проверяется на двух платформах и в двух архитектурных стадиях.

### 4.1 PR5 на Windows

1. Запускаем проект: окно 1280×720, светлая тема, открыт раздел «Приют».
2. Переключаем вкладки: видны соответствующие разделы «Питомцы» и «Помочь».
3. Открываем список питомцев: доступны семь статических строк из `x:Array`.
4. Выполняем поиск: при отсутствии совпадения появляется «Ничего не найдено»; при совпадении строка выбирается.
5. Нажимаем «Отправить заявку» без имени: появляется alert «Укажите имя».
6. Заполняем форму: в сообщении отображаются имя, дата, время, комментарий и опыт; счётчик увеличивается.
7. В разделе «Помочь» меняем подписку и ползунок: меняются текст и размер описания.

Доказательства: [PR5 Windows — итоговый снимок](src/evidence/pr5-windows-final.png), [PR5 Android — основной экран](src/evidence/pr5-android-final.png).

### 4.2 PR5 на Android

1. Устанавливаем signed APK на эмулятор.
2. Проверяем вертикальную вёрстку и прокрутку: элементы не накладываются друг на друга.
3. Выполняем поиск `zzz`: появляется «Ничего не найдено».
4. Выбираем строку списка: подпись показывает выбранного питомца, например «Выбрано: Мурка, 4 месяца».

Полный финальный сценарий формы и всех контроллов на Android в сохранённом наборе проверок не завершён; это отмечено в логах и контексте работы.

### 4.3 PR6 на Windows

1. Переключаем вкладки — видимость разделов управляется привязками, без обработчика в странице.
2. Выполняем поиск по имени: выбранная запись и подпись обновляются.
3. Заполняем форму и меняем дату и время.
4. Отправляем заявку несколько раз: счётчик увеличивается, например до «Отправлено: 2».
5. В разделе «Помочь» проверяем подписку и ползунок.

Сохранены состояния Windows-интерфейса, включая date/time и итог формы. Обычная мышь не эмулирует сенсорный свайп, поэтому Windows `SwipeView` не считается полностью доказанным только по mouse drag.

### 4.4 PR6 на Android

1. Поиск `zzz` показывает «Ничего не найдено»; исходная коллекция при этом не фильтруется — поиск по заданию выбирает запись, а не перестраивает список.
2. Форма отправляется: сохраняется «Отправлено: 1» и результат с датой, временем, комментарием и опытом.
3. Тouch-свайп открывает кнопку «Убрать»; после удаления «Барсик» подпись меняется с «7 из 12» на «6 из 11».
4. Подписка меняет текст на «Подписка оформлена», ползунок меняет значение с 16 на 15.

Доказательства: [PR6 Android — финальный значок](src/evidence/pr6-android-badge-fixed.png), [отправка формы](src/evidence/pr6-android-submit.png), [свайп открывает «Убрать»](src/evidence/pr6-android-swipe-open.png), [после удаления](src/evidence/pr6-android-swipe-removed.png), [раздел «Помочь»](src/evidence/pr6-android-help-changed.png).

![PR6 на Android: значок «Новенький» закреплён в правом верхнем углу шапки](src/evidence/pr6-android-badge-fixed.png)

### 4.5 Автоматическая проверка ViewModel

Отдельный check в `src/checks/vm-check/` проверяет начальные данные, поиск, выбор, подписку, отправку и удаление. Итог:

```text
ViewModel checks passed.
```

После удаления одной привитой записи остаётся 11 записей, и расчёт даёт **6 из 11**.

> Кириллический ввод через PowerShell `adb shell input text` в отдельном Android-сценарии давал системную ошибку `NullPointerException`. Поиск по кириллице подтверждён ViewModel-check; Android-проверка неудачного запроса `zzz` выполнена отдельно.

---

## 5. Основные блоки кода: что это, как устроено и почему выбрано

### 5.1 .NET MAUI: один проект для двух платформ

```xml
<TargetFrameworks>net11.0-android;net11.0-windows10.0.19041.0</TargetFrameworks>
<UseMaui>true</UseMaui>
<AndroidEnableFastDeployment>false</AndroidEnableFastDeployment>
```

- **Что это:** настройки сборки проекта.
- **Как устроено:** `TargetFrameworks` перечисляет целевые платформы, `UseMaui` подключает MAUI, а настройка Fast Deployment влияет на содержимое Debug APK.
- **Принцип:** одно описание приложения компилируется для разных платформ; платформенные элементы создаются нативными для каждой из них.
- **Почему это нужно:** не пришлось поддерживать два отдельных кода для Windows и Android. Fast Deployment отключён, чтобы при прямой установке APK не возникало проблем с отсутствующими managed assembly.

### 5.2 Окно и светлая тема

```csharp
UserAppTheme = AppTheme.Light;

return new Window(new MainPage())
{
    Title = "Приют «Хвост»",
    Width = 1280,
    Height = 720
};
```

В PR6 вместо `MainPage` создаётся `V14Page`.

- **Что это:** настройка внешнего вида приложения при создании окна.
- **Как устроено:** `UserAppTheme` фиксирует светлую тему, а свойства `Window` задают заголовок и размеры.
- **Принцип:** внешний вид не зависит от системной тёмной темы Windows.
- **Почему это нужно:** макет варианта требует светлую тему и окно именно 1280×720; на Android размер окна не применяется так же, как на Windows — там используется весь экран.

### 5.3 Контейнеры и адаптивная разметка

```xml
<ScrollView>
    <StackLayout Padding="12" Spacing="12"
                 Orientation="{OnPlatform WinUI=Horizontal, Android=Vertical}">
```

| Контейнер | Что делает |
|---|---|
| `VerticalStackLayout` / `HorizontalStackLayout` | Располагает элементы столбиком или строкой |
| `Grid` | Раскладывает элементы по строкам и столбцам |
| `FlexLayout` | Размещает теги в строку и переносит их при нехватке места |
| `AbsoluteLayout` | Позволяет элементам перекрываться и задаёт координаты |
| `ScrollView` | Позволяет прокручивать содержимое, которое не помещается на экране |
| `Border` | Рисует рамку вокруг содержимого |

- **Что это:** способ расположения элементов интерфейса.
- **Как устроено:** каждый контейнер применяет свои правила расположения вложенных элементов.
- **Принцип:** `OnPlatform` выбирает значение свойства отдельно для WinUI и Android.
- **Почему это нужно:** на Windows три зоны располагаются горизонтально, а на узком Android-экране вертикальная компоновка не создаёт наложений.

Финальный значок «Новенький» использует пропорциональную позицию:

```xml
<Border BackgroundColor="#C62828" Padding="7,3" Margin="0,8,8,0"
        StrokeShape="RoundRectangle 12"
        AbsoluteLayout.LayoutBounds="1,0,-1,-1"
        AbsoluteLayout.LayoutFlags="PositionProportional">
```

Здесь `1,0` означает правый верхний угол, `PositionProportional` интерпретирует позицию относительно контейнера, а `-1` для ширины и высоты означает автоматический размер. Поэтому текст не обрезается, а значок остаётся справа на обеих платформах.

### 5.4 PR5: статический список через `x:Array`

```xml
<ContentPage.Resources>
    <x:Array x:Key="PetItems" Type="{x:Type x:String}">
        <x:String>Барсик, 2 года</x:String>
        <x:String>Мурка, 4 месяца</x:String>
        <!-- остальные записи -->
    </x:Array>
</ContentPage.Resources>

<CollectionView ItemsSource="{StaticResource PetItems}" />
```

- **Что это:** статический список данных прямо в XAML.
- **Как устроено:** `x:Array` создаёт массив строк, `x:Key` даёт ему имя, а `StaticResource` передаёт массив в `ItemsSource`.
- **Принцип:** разметка одновременно описывает внешний вид и начальные данные.
- **Почему это нужно:** именно так устроен PR5 по заданию; в следующей работе список заменяется моделью и `ObservableCollection`.

### 5.5 PR5: обработчики событий

```csharp
private void OnTabChanged(object? sender, CheckedChangedEventArgs e)
{
    if (!e.Value)
        return;

    ShelterSection.IsVisible = Tab1.IsChecked;
    PetsSection.IsVisible = Tab2.IsChecked;
    HelpSection.IsVisible = Tab3.IsChecked;
}
```

Поиск использует LINQ:

```csharp
string? found = items.FirstOrDefault(item =>
    item.Contains(query, StringComparison.OrdinalIgnoreCase));
```

- **Что это:** код, который выполняется при действии пользователя.
- **Как устроено:** `x:Name` создаёт доступ к элементам страницы, событие вызывает метод, а метод меняет свойства элементов.
- **Принцип:** событие `CheckedChanged` возникает и при снятии, и при установке флажка, поэтому обрабатывается только значение `true`.
- **Почему это нужно:** PR5 проверяет именно связку «элементы интерфейса + обработчики событий». `OrdinalIgnoreCase` делает поиск независимым от регистра.

Отправка формы использует асинхронный alert:

```csharp
private async void OnSubmitClicked(object? sender, EventArgs e)
{
    // проверка и формирование сообщения
    await DisplayAlertAsync("Отправить заявку", message, "OK");
}
```

`async void` допустим здесь, потому что это обработчик события; `await` ждёт закрытия alert.

### 5.6 PR6: MVVM и `BindingContext`

```csharp
public V14Page()
{
    InitializeComponent();
    BindingContext = new V14ViewModel();
}
```

| Часть MVVM | Что содержит в этом проекте |
|---|---|
| **Model** | `Pet` и набор записей `PetData.All` |
| **View** | `V14Page.xaml` и его привязки |
| **ViewModel** | `V14ViewModel`: свойства, команды и расчёты |

- **Что это:** точка соединения страницы и модели представления.
- **Как устроено:** `InitializeComponent()` создаёт разметку, после чего все привязки без явного `Source` начинают искать данные в `BindingContext`.
- **Принцип:** View отвечает за отображение, ViewModel — за данные и команды.
- **Почему это нужно:** страница не содержит обработчиков и не знает подробностей работы с коллекциями; логика сосредоточена в `V14ViewModel`.

### 5.7 `[ObservableProperty]`, `[RelayCommand]` и `CommunityToolkit.Mvvm`

```csharp
public partial class V14ViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
    public partial string Name { get; set; } = "";

    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void Submit()
    {
        // формирование результата
    }

    private bool CanSubmit() => !string.IsNullOrWhiteSpace(Name);
}
```

- **Что это:** генераторы кода из пакета **CommunityToolkit.Mvvm 8.4.2**.
- **Как устроено:** `[ObservableProperty]` генерирует свойство с уведомлением об изменении; `[RelayCommand]` генерирует команду, например `SubmitCommand`.
- **Принцип:** вместо ручного написания `INotifyPropertyChanged` и `ICommand` класс объявляется `partial`, а генератор добавляет остальное во время компиляции.
- **Почему это нужно:** интерфейс автоматически обновляется при изменении данных. `[NotifyCanExecuteChangedFor]` заставляет команду заново проверить `CanSubmit`, когда пользователь вводит имя.

### 5.8 Привязки и скомпилированные типы

```xml
<Entry Text="{Binding Name}" />
<Button Text="Отправить заявку" Command="{Binding SubmitCommand}" />
```

Страница содержит:

```xml
x:DataType="vm:V14ViewModel"
```

- **Что это:** `Binding` связывает свойство элемента с источником данных; `x:DataType` сообщает компилятору тип источника.
- **Как устроено:** при изменении `Name` обновляется `Entry.Text`; нажатие кнопки вызывает `SubmitCommand`.
- **Принцип:** привязка заменяет ручное копирование значений между кодом и элементами.
- **Почему это нужно:** опечатка в имени свойства обнаруживается при сборке, а не проявляется позже как пустая надпись.

Пример привязки между двумя элементами страницы:

```xml
<RadioButton x:Name="Tab1" Content="Приют" IsChecked="True" />
<VerticalStackLayout
    IsVisible="{Binding Source={x:Reference Tab1}, Path=IsChecked,
                        x:DataType=RadioButton}" />
```

Здесь модель представления не нужна: один элемент привязан к другому.

#### Дополнительные привязки формы и ползунка

Для группы `RadioButton` выбранное значение связывается с моделью:

```xml
<VerticalStackLayout RadioButtonGroup.GroupName="FormOption"
                     RadioButtonGroup.SelectedValue="{Binding FormOption}">
    <RadioButton Content="Есть питомцы" Value="Есть питомцы" />
    <RadioButton Content="Первый питомец" Value="Первый питомец" />
</VerticalStackLayout>
```

Для ползунка не нужно отдельное свойство ViewModel: привязка идёт напрямую к элементу, а `StringFormat` оформляет число:

```xml
<Slider x:Name="FontSlider" Minimum="12" Maximum="24" Value="16" />
<Label Text="{Binding Source={x:Reference FontSlider}, Path=Value,
                      StringFormat='{0:F0}', x:DataType=Slider}" />
```

В шаблоне списка `EmptyView` показывает «Ничего не найдено», если коллекция пуста. Это отдельный способ сообщить пользователю о результате, не меняя саму коллекцию.

### 5.9 Коллекции, шаблоны и удаление свайпом

```csharp
public ObservableCollection<Pet> Items { get; } = new(PetData.All);
```

```xml
<CollectionView ItemsSource="{Binding Items}" SelectionMode="Single">
    <CollectionView.ItemTemplate>
        <DataTemplate x:DataType="models:Pet">
            <!-- фото, имя, возраст и вес -->
        </DataTemplate>
    </CollectionView.ItemTemplate>
</CollectionView>
```

Для `SwipeItem` внутри шаблона команда модели представления вызывается через `RelativeSource`:

```xml
<SwipeItem Text="Убрать"
           Command="{Binding Source={RelativeSource AncestorType={x:Type vm:V14ViewModel}},
                             Path=RemoveCommand,
                             x:DataType=vm:V14ViewModel}"
           CommandParameter="{Binding .}" />
```

- **Что это:** `ObservableCollection<T>` хранит изменяемую коллекцию, `DataTemplate` описывает один элемент списка, `SwipeView` добавляет действие по свайпу.
- **Как устроено:** внутри шаблона текущий объект — это `Pet`; `{Binding .}` передаёт его в команду, а `RelativeSource` находит предка с `V14ViewModel`.
- **Принцип:** коллекция сообщает списку об удалении, поэтому интерфейс обновляется без ручного перерисовывания.
- **Почему это нужно:** одна разметка описывает все строки, а команда удаляет конкретную запись и пересчитывает статистику.

### 5.10 Расчёт `ProgressBar`

```csharp
private void UpdateAvailable()
{
    int total = Items.Count;
    int vaccinated = Items.Count(pet => pet.IsVaccinated);
    AvailableShare = total == 0 ? 0 : (double)vaccinated / total;
    AvailableText = $"{vaccinated} из {total}";
}
```

Метод вызывается в конструкторе и после `Remove`.

- **Что это:** расчёт доли привитых питомцев для `ProgressBar` и текстовой подписи.
- **Как устроено:** LINQ `Count` с условием считает привитых, деление даёт значение от 0 до 1, а строка формирует понятный результат «7 из 12».
- **Принцип:** данные и отображаемое значение обновляются вместе.
- **Почему это нужно:** после удаления записи полоса и подпись не остаются устаревшими.

---

## 6. Материалы для повторения и защиты

- Требования PR5: `src/references/pr5/pr5_1.txt` и `src/references/pr5/pr5_2.txt`.
- Требования PR6: `src/references/pr6/document_1.txt` и `src/references/pr6/document_2.txt`.
- Логи сборок: `src/logs/`.
- Доказательства интерфейсных проверок: `src/evidence/`.
- Проверка ViewModel: `src/checks/vm-check/Program.cs` и `src/logs/vm-check-final.log`.

Главная идея проекта: **PR5 показывает, как страница работает через события; PR6 показывает, как та же страница работает через данные, привязки и команды.**

---

## 7. Глоссарий

| Термин | Простое объяснение |
|---|---|
| **.NET MAUI** | Фреймворк для создания приложений на C# и XAML для Windows, Android и других платформ. |
| **XAML** | Разметка, которая описывает элементы интерфейса и их свойства. |
| **BindingContext** | Объект, от которого страница берёт данные для привязок. |
| **Привязка (Binding)** | Связь между свойством элемента интерфейса и свойством источника данных. |
| **MVVM** | Паттерн разделения интерфейса, логики и данных: View, ViewModel, Model. |
| **ViewModel** | Класс, который хранит данные экрана и команды для его действий. |
| **ObservableObject** | Базовый класс CommunityToolkit, который помогает уведомлять об изменении свойств. |
| **[ObservableProperty]** | Атрибут, после которого генератор создаёт свойство с уведомлением об изменении. |
| **[RelayCommand]** | Атрибут, после которого генератор создаёт команду из метода. |
| **ObservableCollection<T>** | Коллекция, которая сообщает списку об добавлении и удалении элементов. |
| **DataTemplate / x:DataType** | Шаблон одного элемента списка и тип данных внутри него. |
| **APK** | Пакет Android-приложения, который можно установить на устройство или эмулятор. |
