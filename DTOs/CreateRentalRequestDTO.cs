using System.ComponentModel.DataAnnotations;

namespace Test_Example.DTOs;

public class CreateRentalRequestDTO
{
    [Required]
    public int Id { get; set; }
    [Required]
    public DateTime RentalDate { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one movie is required.")]
    public List<CreateRentalMovieRequestDTO> Movies { get; set; } = new();
}