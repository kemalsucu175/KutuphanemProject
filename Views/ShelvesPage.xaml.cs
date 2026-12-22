using Kutuphanem.ViewModels;

namespace Kutuphanem.Views;

public partial class ShelvesPage : ContentPage
{
    private readonly ShelvesViewModel _viewModel;

    public ShelvesPage(ShelvesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}