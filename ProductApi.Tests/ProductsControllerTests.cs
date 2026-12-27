using Microsoft.AspNetCore.Mvc;
using ProductApi.Controllers;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Tests;

// xUnit creates a new instance per test, so each test starts with an empty store.
public class ProductsControllerTests
{
    private readonly ProductsController _controller = new(new ProductStore());

    private static ProductRequest Request(string name = "Keyboard", decimal price = 1499m, int quantity = 10) =>
        new() { Name = name, Price = price, Quantity = quantity };

    private Product CreateProduct(string name = "Keyboard")
    {
        var result = _controller.Create(Request(name));
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        return Assert.IsType<Product>(created.Value);
    }

    [Fact]
    public void Create_ReturnsCreatedProductWithId()
    {
        var result = _controller.Create(Request());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var product = Assert.IsType<Product>(created.Value);
        Assert.Equal(1, product.Id);
        Assert.Equal("Keyboard", product.ProductName);
        Assert.Equal(1499m, product.Price);
        Assert.Equal(10, product.Quantity);
        Assert.Equal(nameof(ProductsController.GetById), created.ActionName);
    }

    [Fact]
    public void GetAll_WhenEmpty_ReturnsEmptyList()
    {
        var result = _controller.GetAll();

        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public void GetAll_ReturnsProductsInIdOrder()
    {
        CreateProduct("Keyboard");
        CreateProduct("Mouse");

        var products = _controller.GetAll().Value;

        Assert.NotNull(products);
        Assert.Equal(2, products.Count);
        Assert.Equal("Keyboard", products[0].ProductName);
        Assert.Equal("Mouse", products[1].ProductName);
    }

    [Fact]
    public void GetById_WhenFound_ReturnsProduct()
    {
        var product = CreateProduct();

        var result = _controller.GetById(product.Id);

        Assert.NotNull(result.Value);
        Assert.Equal(product.Id, result.Value.Id);
    }

    [Fact]
    public void GetById_WhenMissing_ReturnsNotFound()
    {
        var result = _controller.GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Update_WhenFound_ChangesProduct()
    {
        var product = CreateProduct();

        var result = _controller.Update(product.Id, Request("Mouse", 499m, 3));

        Assert.IsType<NoContentResult>(result);
        var updated = _controller.GetById(product.Id).Value;
        Assert.NotNull(updated);
        Assert.Equal("Mouse", updated.ProductName);
        Assert.Equal(499m, updated.Price);
        Assert.Equal(3, updated.Quantity);
    }

    [Fact]
    public void Update_WhenMissing_ReturnsNotFound()
    {
        var result = _controller.Update(99, Request());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Delete_WhenFound_RemovesProduct()
    {
        var product = CreateProduct();

        var result = _controller.Delete(product.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.IsType<NotFoundResult>(_controller.GetById(product.Id).Result);
    }

    [Fact]
    public void Delete_WhenMissing_ReturnsNotFound()
    {
        var result = _controller.Delete(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
