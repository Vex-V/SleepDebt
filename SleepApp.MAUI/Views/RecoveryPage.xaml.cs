using SleepApp.MAUI.ViewModels;

namespace SleepApp.MAUI.Views;

public partial class RecoveryPage : ContentPage
{
    public RecoveryPage(RecoveryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
