using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
namespace AspCoreFirstApp.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _set;
    public GenericRepository(DbContext context) { _context = context; _set = context.Set<T>(); }

    public async Task<List<T>> GetAllAsync() => await _set.AsNoTracking().ToListAsync();
    public async Task<T?> GetByIdAsync(object id) => await _set.FindAsync(id);
    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> p) => await _set.AsNoTracking().Where(p).ToListAsync();
    public async Task AddAsync(T e) => await _set.AddAsync(e);
    public void Update(T e) => _set.Update(e);
    public void Remove(T e) => _set.Remove(e);
    public IQueryable<T> Query() => _set;
}