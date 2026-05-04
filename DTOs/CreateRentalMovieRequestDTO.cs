using System.ComponentModel.DataAnnotations;

namespace Test_Example.DTOs;

public class CreateRentalMovieRequestDTO
{
    [Required]
    public string Title { get; set; } = null!;
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Rental price must be non-negative.")]
    public decimal RentalPrice { get; set; }
}