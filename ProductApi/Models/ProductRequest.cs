using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models;

// What clients send on create and update. The Id is set by the server.
public class ProductRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }
}
