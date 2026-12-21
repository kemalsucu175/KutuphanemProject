using Kutuphanem.Models;

namespace Kutuphanem.Services;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books =
    [
        new Book { Id = 1, Title = "Kürk Mantolu Madonna", Author = "Sabahattin Ali",
            PageCount = 160, Shelf = Shelves.All[0], Status = ReadingStatus.Okundu },
        new Book { Id = 2, Title = "Tutunamayanlar", Author = "Oğuz Atay",
            PageCount = 724, Shelf = Shelves.All[1], Status = ReadingStatus.Okunuyor }
    ];

    private int _nextId = 3;
    public Task<IReadOnlyList<Book>> GetAllAsync()
    {
        IReadOnlyList<Book> ordered = _books.OrderBy(b => b.Title).ToList();
        return Task.FromResult(ordered);
    }
    public Task<int> SaveAsync(Book book)
    {
        if (book.Id == 0)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }
        else
        {
            int index = _books.FindIndex(b => b.Id == book.Id);
            if (index >= 0) _books[index] = book;
        }

        return Task.FromResult(book.Id);
    }

    public Task DeleteAsync(int id)
    {
        _books.RemoveAll(b => b.Id == id);
        return Task.CompletedTask;
    }
}