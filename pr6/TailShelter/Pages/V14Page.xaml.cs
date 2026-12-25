using TailShelter.ViewModels;

namespace TailShelter.Pages;

public partial class V14Page : ContentPage
{
    public V14Page()
    {
        InitializeComponent();
        BindingContext = new V14ViewModel();
    }
}
