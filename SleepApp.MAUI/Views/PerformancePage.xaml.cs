using SleepApp.MAUI.ViewModels;

namespace SleepApp.MAUI.Views;

public partial class PerformancePage : ContentPage
{
    private readonly PerformanceViewModel _vm;

    public PerformancePage(PerformanceViewModel vm)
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
