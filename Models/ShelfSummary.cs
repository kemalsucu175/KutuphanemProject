namespace Kutuphanem.Models;

public record ShelfSummary(string Name, int Count)
{
    public string CountText => $"{Count} kitap";
}