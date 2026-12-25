using TailShelter.Pages;

namespace TailShelter;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new V14Page())
        {
            Title = "Приют «Хвост»",
            Width = 1280,
            Height = 720
        };
    }
}
