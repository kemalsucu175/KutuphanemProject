using SQLite;

namespace Kutuphanem.Models;

[Table("shelves")]
public class Shelf
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(40), Unique]
    public string Name { get; set; } = "";
}