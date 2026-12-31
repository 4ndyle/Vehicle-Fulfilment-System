using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs;

public class OrderRequestDTO
{
    [Required]
    public string model { get; set; } = string.Empty;

    [Range(1, double.MaxValue)]
    public int amount { get; set; }
}
