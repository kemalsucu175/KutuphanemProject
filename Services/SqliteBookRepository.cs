using Kutuphanem.Models;
using SQLite;

namespace Kutuphanem.Services;

public class SqliteBookRepository : IBookRepository
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteBookRepository(string databasePath)
        => _databasePath = databasePath;
    
    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;

        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;

            var connection = new SQLiteAsyncConnection(_databasePath, Flags);
            await connection.CreateTableAsync<Book>();
            var shelfTable = await connection.CreateTableAsync<Shelf>();
            if (shelfTable == CreateTableResult.Created)
            {
                foreach (string name in Shelves.All)
                    await connection.InsertAsync(new Shelf { Name = name });
            }

            _connection = connection;
            return _connection;
        }
        finally { _gate.Release(); }
        
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Book>().OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<int> SaveAsync(Book book)
    {
        var db = await ConnectAsync();

        if (book.Id == 0) await db.InsertAsync(book);
        else              await db.UpdateAsync(book);

        return book.Id;
    }

    public async Task DeleteAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Book>(id);
    }

    public async Task<IReadOnlyList<Shelf>> GetShelvesAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Shelf>().OrderBy(s => s.Name).ToListAsync();
    }

    public async Task AddShelfAsync(string name)
    {
        var db = await ConnectAsync();
        await db.InsertAsync(new Shelf { Name = name });
    }

    public async Task DeleteShelfAsync(string name)
    {
        var db = await ConnectAsync();
        await db.Table<Shelf>().DeleteAsync(s => s.Name == name);
    }
}
