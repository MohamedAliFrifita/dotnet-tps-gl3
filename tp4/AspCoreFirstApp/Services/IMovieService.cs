using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Services;

public interface IMovieService
{
    Task<Movie?> GetWithGenreAsync(int id);
    Task CreateAsync(Movie movie);
    Task<bool> UpdateAsync(int id, string name, Guid genreId);
    Task DeleteAsync(int id);
    Task<List<SelectListItem>> GetGenreItemsAsync(Guid? selected = null);
    Task<bool> GenreExistsAsync(Guid id);
    Task<MovieDetailsViewModel?> GetDetailsAsync(int id);
    Task<PagedResult<Movie>> GetPageAsync(string? sortOrder, int page, int pageSize);
    Task AddReviewAsync(int movieId, int rating, string? comment, string? tags);

    // I.4
    Task<List<Movie>> GetByGenreChosenAsync(Guid genreId);
    Task<List<Movie>> GetAllOrderedAsync();
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
    Task<PagedResult<Movie>> GetAvailableByGenrePagedAsync(Guid genreId, string? sortOrder, int page, int pageSize);
    Task<PagedResult<Movie>> GetAvailableByGenrePagedBadAsync(Guid genreId, int page, int pageSize);

    // I.5
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    Task<bool> MovieExistsAsync(int id);
}