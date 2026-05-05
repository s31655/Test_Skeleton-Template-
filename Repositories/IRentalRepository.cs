using Test_Example.DTOs;

public interface IRentalRepository
{
    // GET 
    Task<CustomerRentalsResponseDTO?> GetCustomerRentalsAsync(int customerId);

    // GET by ID
    Task<RentalResponseDTO?> GetRentalByIdAsync(int rentalId);

    // CREATE 
    Task CreateRentalAsync(int customerId, CreateRentalRequestDTO request);
    //ADD
    Task AddCustomerAsync(CustomerDTO customer);

    // UPDATE
    Task UpdateRentalAsync(int customerId, int rentalId, CreateRentalRequestDTO request);

    // DELETE 
    Task DeleteRentalAsync(int customerId, int rentalId);
}