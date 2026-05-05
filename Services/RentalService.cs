using Test_Example.DTOs;
using Test_Example.Repositories;

public class RentalService : IRentalService
{
    private readonly IRentalRepository _repository;

    public RentalService(IRentalRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerRentalsResponseDTO?> GetCustomerRentalsAsync(int customerId)
    {
        return await _repository.GetCustomerRentalsAsync(customerId);
    }

    public async Task<RentalResponseDTO?> GetRentalByIdAsync(int rentalId)
    {
        return await _repository.GetRentalByIdAsync(rentalId);
    }

    public async Task CreateRentalAsync(int customerId, CreateRentalRequestDTO request)
    {
        await _repository.CreateRentalAsync(customerId, request);
    }
    public Task AddCustomerAsync(CustomerDTO customer)
    {
        return _repository.AddCustomerAsync(customer);
    }

    public async Task UpdateRentalAsync(int customerId, int rentalId, CreateRentalRequestDTO request)
    {
        await _repository.UpdateRentalAsync(customerId, rentalId, request);
    }

    public async Task DeleteRentalAsync(int customerId, int rentalId)
    {
        await _repository.DeleteRentalAsync(customerId, rentalId);
    }
}