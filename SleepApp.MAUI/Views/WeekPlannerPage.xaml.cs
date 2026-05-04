using SleepApp.MAUI.ViewModels;

namespace SleepApp.MAUI.Views;

public partial class WeekPlannerPage : ContentPage
{
    public WeekPlannerPage(WeekPlannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
