using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> Users = new()
    {
        new User
        {
            Id=1,
            Name="John",
            Email="john@test.com"
        }
    };

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Users);
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var user = Users.FirstOrDefault(x => x.Id == id);

        if(user==null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public IActionResult Post(User user)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        Users.Add(user);

        return Created("", user);
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, User user)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var old = Users.FirstOrDefault(x => x.Id == id);

        if (old == null)
        {
            return NotFound();
        }

        old.Name = user.Name;
        old.Email = user.Email;

        return Ok(old);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user=Users.FirstOrDefault(x=>x.Id==id);

        if(user==null)
            return NotFound();

        Users.Remove(user);

        return NoContent();
    }
}