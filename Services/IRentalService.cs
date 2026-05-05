using Test_Example.DTOs;

public interface IRentalService
{
    Task<CustomerRentalsResponseDTO?> GetCustomerRentalsAsync(int customerId);
    Task<RentalResponseDTO?> GetRentalByIdAsync(int rentalId);
    Task CreateRentalAsync(int customerId, CreateRentalRequestDTO request);
    Task AddCustomerAsync(CustomerDTO customer);
    Task UpdateRentalAsync(int customerId, int rentalId, CreateRentalRequestDTO request);
    Task DeleteRentalAsync(int customerId, int rentalId);
}