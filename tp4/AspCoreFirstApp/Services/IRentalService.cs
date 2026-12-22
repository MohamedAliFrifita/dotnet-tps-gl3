using AspCoreFirstApp.ViewModels;
namespace AspCoreFirstApp.Services;

public record RentResult(bool Success, string? Error = null);

public interface IRentalService
{
    Task<List<RentalHistoryItemVm>> GetRentalHistoryAsync(int customerId);        // I.6
    Task<List<RentalHistoryItemVm>> GetLastRentalsAsync(int customerId, int n);   // n°9
    Task<List<MovieRentCountVm>> GetMostRentedMoviesAsync(int n);                 // n°10
    Task<List<string>> GetNeverRentedMoviesAsync();                               // n°11
    Task<double> GetAverageRentalsPerCustomerAsync();   
    Task<RentResult> RentAsync(int movieId, string userId);
    Task<RentalDetailsVm?> GetRentalDetailsInsecureAsync(int rentalId);          // Q11 : version vulnérable (démo)
    Task<RentalDetailsVm?> GetRentalDetailsAsync(int rentalId, string userId);   // Q11 : version corrigée                          // n°12
}