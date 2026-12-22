using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kutuphanem.Models;
using Kutuphanem.Services;
using System.Diagnostics;
using SQLite;

namespace Kutuphanem.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly IBookRepository _repository;
    private readonly List<Book> _allBooks = [];
    private int _editingId;

    public BooksViewModel(IBookRepository repository) => _repository = repository;

    public ObservableCollection<Book> Books { get; } = [];
    public ObservableCollection<string> ShelfOptions { get; } = [];
    public ReadingStatus[] StatusOptions { get; } = Enum.GetValues<ReadingStatus>();
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _title = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _author = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _pageCountText = "";

    [ObservableProperty] private string _summary = "";
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _shelf = "";
    [ObservableProperty] private ReadingStatus _status;
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private string _emptyMessage = "";
    [ObservableProperty] private string _saveMessage = "";
    [ObservableProperty] private string _errorMessage = "";

    [RelayCommand]
    private async Task LoadShelvesAsync()
    {
        string current = Shelf;
        try
        {
            var shelves = await _repository.GetShelvesAsync();
            ShelfOptions.Clear();
            foreach (var shelf in shelves)
                ShelfOptions.Add(shelf.Name);
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Raflar açılamadı. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }

        Shelf = ShelfOptions.Contains(current)
            ? current
            : ShelfOptions.FirstOrDefault() ?? "";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            ErrorMessage = "";
            var all = await _repository.GetAllAsync();
            _allBooks.Clear();
            _allBooks.AddRange(all);
            ApplyFilter();
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Kitaplar açılamadı. Tekrar dene.";
            Debug.WriteLine(ex);
        }
        finally { IsBusy = false; }
    }

    private void ApplyFilter()
    {
        Books.Clear();
        foreach (var book in _allBooks.Where(Matches)
                     .OrderBy(b => b.Title, StringComparer.CurrentCulture))
            Books.Add(book);

        StatusMessage = $"{Books.Count} kitap";
        EmptyMessage = _allBooks.Count == 0
            ? "Henüz kitap eklemedin."
            : "Aramana uyan kitap yok.";
    }

    private bool Matches(Book book) =>
        string.IsNullOrWhiteSpace(SearchText)
        || book.Title.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase)
        || book.Author.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase);
    private bool CanSave() =>
        !string.IsNullOrWhiteSpace(Title)
        && !string.IsNullOrWhiteSpace(Author)
        && int.TryParse(PageCountText, out int pages)
        && pages > 0
        && !string.IsNullOrWhiteSpace(Shelf);

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        var book = new Book
        {
            Id = _editingId,
            Title = Title.Trim(),
            Author = Author.Trim(),
            PageCount = int.Parse(PageCountText),
            Summary = (Summary ?? "").Trim(),
            Shelf = Shelf,
            Status = Status
        };

        try
        {
            await _repository.SaveAsync(book);
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Kitap kaydedilemedi. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }
        ErrorMessage = "";
        New();
        SaveMessage = $"{book.Title} kaydedildi.";
        await LoadAsync();
    }
    [RelayCommand]
    private void New()
    {
        _editingId = 0;
        Title = "";
        Author = "";
        PageCountText = "";
        Summary = "";
        Shelf = ShelfOptions.FirstOrDefault() ?? "";
        Status = ReadingStatus.Okunacak;
        SaveMessage = "";
    }

    public void Edit(Book book)
    {
        _editingId = book.Id;
        Title = book.Title;
        Author = book.Author;
        PageCountText = book.PageCount.ToString();
        Summary = book.Summary;
        Shelf = book.Shelf;
        Status = book.Status;
        SaveMessage = "";
    }

    [RelayCommand]
    private async Task DeleteAsync(Book? book)
    {
        if (book is null) return;

        try
        {
            await _repository.DeleteAsync(book.Id);
        }
        catch (SQLiteException ex)
        {
            ErrorMessage = "Kitap silinemedi. Tekrar dene.";
            Debug.WriteLine(ex);
            return;
        }
        if (_editingId == book.Id) New();
        await LoadAsync();
    }
}