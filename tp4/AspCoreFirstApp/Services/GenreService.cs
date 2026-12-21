using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
namespace AspCoreFirstApp.Services;

public interface IGenreService { Task<List<Genre>> GetAllAsync(); Task CreateAsync(Genre genre); }
public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _repo;
    private readonly IUnitOfWork<ApplicationDbContext> _uow;
    public GenreService(IGenericRepository<Genre> repo, IUnitOfWork<ApplicationDbContext> uow) => (_repo, _uow) = (repo, uow);
    public async Task<List<Genre>> GetAllAsync() => (await _repo.GetAllAsync()).OrderBy(g => g.Name).ToList();
    public async Task CreateAsync(Genre genre) { await _repo.AddAsync(genre); await _uow.SaveChangesAsync(); }
}