using SQLite;

namespace Kutuphanem.Models;

[Table("books")]
public class Book
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(120)]
    public string Title { get; set; } = "";

    [NotNull, MaxLength(80)]
    public string Author { get; set; } = "";

    public int PageCount { get; set; }
    public string Summary { get; set; } = "";

    [Indexed]
    public string Shelf { get; set; } = "";

    public ReadingStatus Status { get; set; }

    [Ignore]
    public string InfoLine => $"{Author} · {Status}";
}