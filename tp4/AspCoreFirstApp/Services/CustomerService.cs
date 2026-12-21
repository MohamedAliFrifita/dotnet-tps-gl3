using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
namespace AspCoreFirstApp.Services;

public interface ICustomerService
{
    Task<List<CustomerListItemViewModel>> GetWithIncludeAsync();
    Task<List<CustomerListItemViewModel>> GetLightAsync();
    Task<List<SelectListItem>> GetMembershipItemsAsync();
    Task CreateAsync(Customer c);
}
public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _types;
    private readonly IUnitOfWork<RentalDbContext> _uow;
    public CustomerService(IGenericRepository<Customer> c, IGenericRepository<MembershipType> t, IUnitOfWork<RentalDbContext> u)
        => (_customers, _types, _uow) = (c, t, u);

    public async Task<List<CustomerListItemViewModel>> GetWithIncludeAsync() =>
        (await _customers.Query().AsNoTracking().Include(c => c.MembershipType).OrderBy(c => c.Name).ToListAsync())
            .Select(c => new CustomerListItemViewModel
            { Name = c.Name, Email = c.Email, MembershipName = c.MembershipType?.Name ?? "-", DiscountPercent = c.MembershipType?.DiscountPercent ?? 0 }).ToList();

    public Task<List<CustomerListItemViewModel>> GetLightAsync() =>
        _customers.Query().AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new CustomerListItemViewModel
            { Name = c.Name, Email = c.Email, MembershipName = c.MembershipType!.Name, DiscountPercent = c.MembershipType!.DiscountPercent }).ToListAsync();

    public async Task<List<SelectListItem>> GetMembershipItemsAsync() =>
        (await _types.GetAllAsync()).Select(m => new SelectListItem(m.Name, m.Id.ToString())).ToList();

    public async Task CreateAsync(Customer c) { await _customers.AddAsync(c); await _uow.SaveChangesAsync(); }
}