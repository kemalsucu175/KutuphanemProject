using Kutuphanem.ViewModels;

namespace Kutuphanem.Views;

public partial class EditPage : ContentPage
{
    private readonly BooksViewModel _viewModel;

    public EditPage(BooksViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadShelvesCommand.ExecuteAsync(null);
    }
}