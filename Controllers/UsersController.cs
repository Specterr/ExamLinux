using Microsoft.AspNetCore.Mvc;
using Aboba.Models;

namespace Aboba.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> users = new List<User>
    {
        new User { Id = 1, Name = "Анна", Email = "anna@example.com" },
        new User { Id = 2, Name = "Иван", Email = "ivan@example.com" }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(users);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
            return NotFound();
        return Ok(user);
    }
}