using Microsoft.AspNetCore.Mvc;
using Aboba.Models;

namespace Aboba.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "Ноутбук", Price = 50000 },
        new Product { Id = 2, Name = "Мышь", Price = 1000 }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(products);
    }
}