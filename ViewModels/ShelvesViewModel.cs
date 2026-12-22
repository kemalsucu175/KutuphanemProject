using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kutuphanem.Models;
using Kutuphanem.Services;
using SQLite;

namespace Kutuphanem.ViewModels;

public partial class ShelvesViewModel : ObservableObject
{
    private readonly IBookRepository _repository;
    private readonly List<Book> _allBooks = [];

    public ShelvesViewModel(IBookRepository repository)
        => _repository = repository;

    public ObservableCollection<ShelfSummary> ShelfList { get; } = [];
    public ObservableCollection<Book> BooksOnShelf { get; } = [];

    [ObservableProperty] private ShelfSummary? _selectedShelf;
    [ObservableProperty] private string _shelfTitle = "Bir rafa dokun";
    [ObservableProperty] private string _errorMessage = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddShelfCommand))]
    private string _newShelfName = "";

    [RelayCommand]
    private async Task LoadAsync()
    {
        IReadOnlyList<Book> all;
        IReadOnlyList<Shelf> shelves;
        try
        {
            all = await _repository.GetAllAsync();
            shelves = await _repository.GetShelvesAsync();
            ErrorMessage = "";
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Raflar açılamadı. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }

        _allBooks.Clear();
        _allBooks.AddRange(all);

        string? selectedName = SelectedShelf?.Name;

        ShelfList.Clear();
        foreach (var shelf in shelves)
            ShelfList.Add(new ShelfSummary(
                shelf.Name,
                _allBooks.Count(b => b.Shelf == shelf.Name)));

        SelectedShelf = ShelfList.FirstOrDefault(s => s.Name == selectedName);
        ShowBooks();
    }

    private bool CanAddShelf() => !string.IsNullOrWhiteSpace(NewShelfName);

    [RelayCommand(CanExecute = nameof(CanAddShelf))]
    private async Task AddShelfAsync()
    {
        string name = NewShelfName.Trim();

        if (ShelfList.Any(s => string.Equals(
                s.Name, name, StringComparison.CurrentCultureIgnoreCase)))
        {
            ErrorMessage = "Bu isimde bir raf zaten var.";
            return;
        }

        try
        {
            await _repository.AddShelfAsync(name);
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Raf eklenemedi. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }

        NewShelfName = "";
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteShelfAsync(ShelfSummary? shelf)
    {
        if (shelf is null) return;

        if (shelf.Count > 0)
        {
            ErrorMessage = $"{shelf.Name} rafında kitap var. Önce kitapları başka rafa taşı veya sil.";
            return;
        }

        try
        {
            await _repository.DeleteShelfAsync(shelf.Name);
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Raf silinemedi. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }

        await LoadAsync();
    }

    partial void OnSelectedShelfChanged(ShelfSummary? value) => ShowBooks();

    private void ShowBooks()
    {
        BooksOnShelf.Clear();
        ShelfTitle = SelectedShelf?.Name ?? "Bir rafa dokun";
        if (SelectedShelf is null) return;

        foreach (var book in _allBooks.Where(b => b.Shelf == SelectedShelf.Name))
            BooksOnShelf.Add(book);
    }
}