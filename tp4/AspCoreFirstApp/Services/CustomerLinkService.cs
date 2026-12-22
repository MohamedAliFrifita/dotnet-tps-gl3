using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
namespace AspCoreFirstApp.Services;

public interface ICustomerLinkService { Task<int> EnsureCustomerAsync(ApplicationUser user); }

public class CustomerLinkService : ICustomerLinkService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IUnitOfWork<RentalDbContext> _uow;
    private readonly UserManager<ApplicationUser> _users;

    public CustomerLinkService(IGenericRepository<Customer> customers,
                               IUnitOfWork<RentalDbContext> uow,
                               UserManager<ApplicationUser> users)
        => (_customers, _uow, _users) = (customers, uow, users);

    // Idempotent : peut être rappelé sans créer de doublon
    public async Task<int> EnsureCustomerAsync(ApplicationUser user)
    {
        // 1) déjà lié et le client existe encore
        if (user.CustomerId is int id && await _customers.Query().AnyAsync(c => c.Id == id))
            return id;

        // 2) un client avec cet e-mail existe déjà (essai précédent à moitié réussi)
        var customer = await _customers.Query().FirstOrDefaultAsync(c => c.Email == user.Email);

        // 3) sinon on le crée (abonnement Standard = Id 1)
        if (customer is null)
        {
            customer = new Customer
            {
                Name = user.Email ?? user.UserName ?? "Client",
                Email = user.Email,
                MembershipTypeId = 1
            };
            await _customers.AddAsync(customer);
            await _uow.SaveChangesAsync();                 // écriture 1 -> RentalDb4
        }

        user.CustomerId = customer.Id;
        var result = await _users.UpdateAsync(user);       // écriture 2 -> IdentityDb4
        if (!result.Succeeded)
            throw new InvalidOperationException("Liaison client/utilisateur impossible.");
        return customer.Id;
    }
}