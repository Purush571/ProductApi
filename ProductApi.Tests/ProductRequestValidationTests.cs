using System.ComponentModel.DataAnnotations;
using ProductApi.Models;

namespace ProductApi.Tests;

public class ProductRequestValidationTests
{
    private static bool IsValid(ProductRequest request) =>
        Validator.TryValidateObject(request, new ValidationContext(request), null, validateAllProperties: true);

    [Fact]
    public void ValidRequest_Passes() =>
        Assert.True(IsValid(new ProductRequest { Name = "Keyboard", Price = 10m, Quantity = 1 }));

    [Fact]
    public void EmptyName_Fails() =>
        Assert.False(IsValid(new ProductRequest { Name = "", Price = 10m, Quantity = 1 }));

    [Fact]
    public void NameOver100Characters_Fails() =>
        Assert.False(IsValid(new ProductRequest { Name = new string('a', 101), Price = 10m, Quantity = 1 }));

    [Fact]
    public void NegativePrice_Fails() =>
        Assert.False(IsValid(new ProductRequest { Name = "Keyboard", Price = -1m, Quantity = 1 }));

    [Fact]
    public void NegativeQuantity_Fails() =>
        Assert.False(IsValid(new ProductRequest { Name = "Keyboard", Price = 10m, Quantity = -1 }));
}
