using Kutuphanem.Models;
using Kutuphanem.ViewModels;

namespace Kutuphanem.Views;

public partial class LibraryPage : ContentPage
{
    private readonly BooksViewModel _viewModel;

    public LibraryPage(BooksViewModel viewModel)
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

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        var button = (Button)sender!;
        var book = (Book)button.CommandParameter;

        _viewModel.Edit(book);
        await Shell.Current.GoToAsync("//edit");
    }
}