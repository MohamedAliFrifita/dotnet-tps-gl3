namespace AspCoreFirstApp.ViewModels;

public class RentalHistoryItemVm { public int Id { get; set; } public string MovieTitle { get; set; } = ""; public DateTime RentedAt { get; set; } }
public record MovieRentCountVm(string Title, int Count);
public class RentalDetailsVm { public int Id { get; set; } public string MovieTitle { get; set; } = ""; public DateTime RentedAt { get; set; } }