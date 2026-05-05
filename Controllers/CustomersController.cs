using Test_Example.DTOs;
using Test_Example.Services;
using Test_Example.Exception;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IRentalService _service;

    public CustomersController(IRentalService service)
    {
        _service = service;
    }

    // GET 
    [HttpGet("{id}/rentals")]
    public async Task<IActionResult> GetCustomerRentals(int id)
    {
        var result = await _service.GetCustomerRentalsAsync(id);    
        if (result == null) return NotFound();
        return Ok(result);
    }

    // GET by ID 
    [HttpGet("{id}/rentals/{rentalId}")]
    public async Task<IActionResult> GetRentalById(int id, int rentalId)
    {
        var result = await _service.GetRentalByIdAsync(rentalId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    // POST
    [HttpPost("{id}/rentals")]
    public async Task<IActionResult> CreateRental(int id, [FromBody] CreateRentalRequestDTO request)
    {
        await _service.CreateRentalAsync(id, request);
        return Created("", null); 
    }

    [HttpPost]
    public async Task<IActionResult> AddCustomer([FromBody] CustomerDto customer)
    {
        await _rentalService.AddCustomerAsync(customer);
        return Ok();
    }

    // PUT 
    [HttpPut("{id}/rentals/{rentalId}")]
    public async Task<IActionResult> UpdateRental(int id, int rentalId, [FromBody] CreateRentalRequestDTO request)
    {
        await _service.UpdateRentalAsync(id, rentalId, request);
        return NoContent();
    }

    // DELETE
    [HttpDelete("{id}/rentals/{rentalId}")]
    public async Task<IActionResult> DeleteRental(int id, int rentalId)
    {
        await _service.DeleteRentalAsync(id, rentalId);
        return NoContent();
    }
}