using Kutuphanem.Models;

namespace Kutuphanem.Services;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync();
    Task<int> SaveAsync(Book book);
    Task DeleteAsync(int id);
    Task<IReadOnlyList<Shelf>> GetShelvesAsync();
    Task AddShelfAsync(string name);
    Task DeleteShelfAsync(string name);
}