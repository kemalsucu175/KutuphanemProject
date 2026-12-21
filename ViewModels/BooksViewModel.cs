using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kutuphanem.Models;
using Kutuphanem.Services;

namespace Kutuphanem.ViewModels;

public partial class BooksViewModel : ObservableObject
{
    private readonly IBookRepository _repository;
    private readonly List<Book> _allBooks = [];
    private int _editingId;

    public BooksViewModel(IBookRepository repository) => _repository = repository;

    public ObservableCollection<Book> Books { get; } = [];
    public List<string> ShelfOptions => Shelves.All;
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
    [ObservableProperty] private string _shelf = Shelves.All[0];
    [ObservableProperty] private ReadingStatus _status;
    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _statusMessage = "";
    [ObservableProperty] private string _emptyMessage = "";
    [ObservableProperty] private string _saveMessage = "";

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            var all = await _repository.GetAllAsync();
            _allBooks.Clear();
            _allBooks.AddRange(all);
            ApplyFilter();
        }
        finally { IsBusy = false; }
    }
    partial void OnSearchTextChanged(string value) => ApplyFilter();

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
        && pages > 0;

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

        await _repository.SaveAsync(book);
        New();
        SaveMessage = $"\"{book.Title}\" kaydedildi.";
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
        Shelf = Shelves.All[0];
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

        await _repository.DeleteAsync(book.Id);
        if (_editingId == book.Id) New();
        await LoadAsync();
    }
}