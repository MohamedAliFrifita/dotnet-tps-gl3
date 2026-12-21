using Microsoft.EntityFrameworkCore;
namespace AspCoreFirstApp.Repositories;

public interface IUnitOfWork<TContext> where TContext : DbContext
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
public class UnitOfWork<TContext> : IUnitOfWork<TContext> where TContext : DbContext
{
    private readonly TContext _ctx;
    public UnitOfWork(TContext ctx) => _ctx = ctx;
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
}