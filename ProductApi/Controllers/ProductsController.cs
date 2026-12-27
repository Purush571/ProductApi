using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ProductStore store) : ControllerBase
{
    // GET api/products
    [HttpGet]
    public ActionResult<List<Product>> GetAll() => store.GetAll();

    // GET api/products/5
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = store.GetById(id);
        return product is null ? NotFound() : product;
    }

    // POST api/products
    [HttpPost]
    public ActionResult<Product> Create(ProductRequest request)
    {
        var product = store.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    // PUT api/products/5
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductRequest request) =>
        store.Update(id, request) ? NoContent() : NotFound();

    // DELETE api/products/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) =>
        store.Delete(id) ? NoContent() : NotFound();
}
