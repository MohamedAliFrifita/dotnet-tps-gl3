namespace AspCoreFirstApp.Models;

public class Rental
{
    public int Id { get; set; }
    public int MovieId { get; set; }   // simple entier, pas de navigation vers Movie
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime RentedAt { get; set; } = DateTime.UtcNow;
}