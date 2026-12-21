namespace AspCoreFirstApp.ViewModels;

public class MovieListItemVm { public string Name { get; set; } = ""; public string GenreName { get; set; } = ""; public bool IsAvailable { get; set; } }
public record GenreCountVm(string GenreName, int Count);
public record PagedResult<T>(List<T> Items, int Page, int PageSize, int Total)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
}