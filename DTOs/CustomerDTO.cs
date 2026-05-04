using System.ComponentModel.DataAnnotations;

namespace Test_Example.DTOs;

public class CustomerDTO
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;
}