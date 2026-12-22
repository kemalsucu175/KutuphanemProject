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
    
    [RelayCommand]
    private async Task LoadAsync()
    {
        IReadOnlyList<Book> all;
        try
        {
            all = await _repository.GetAllAsync();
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

        var summaries = _allBooks
            .GroupBy(b => b.Shelf)
            .Select(g => new ShelfSummary(g.Key, g.Count()))
            .OrderBy(s => s.Name);

        ShelfList.Clear();
        foreach (var summary in summaries)
            ShelfList.Add(summary);

        SelectedShelf = ShelfList.FirstOrDefault(s => s.Name == selectedName);
        ShowBooks();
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