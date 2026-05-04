using SleepApp.MAUI.ViewModels;

namespace SleepApp.MAUI.Views;

public partial class ProjectionPage : ContentPage
{
    private readonly ProjectionViewModel _vm;

    public ProjectionPage(ProjectionViewModel vm)
    {
        InitializeComponent();
        _vm            = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
