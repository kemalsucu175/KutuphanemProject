using Kutuphanem.ViewModels;

namespace Kutuphanem.Views;

public partial class EditPage : ContentPage
{
    public EditPage(BooksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}