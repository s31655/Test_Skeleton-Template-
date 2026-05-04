namespace Test_Example.DTOs;

public class CustomerRentalsResponseDTO
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public List<RentalResponseDTO> Rentals { get; set; } = new();
}