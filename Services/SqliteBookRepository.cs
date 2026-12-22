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
    
}