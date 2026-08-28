using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using UserManegment;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
var app = builder.Build();
app.MapControllers();
app.UseAuthentication();
app.UseAuthentication();


app.Run();

[ApiController]
[Route("users")]
public class UserController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(UserManager.GetUsers());
    }
    [HttpGet("id:int")]
    public IActionResult GetById(int id)
    {
        var user = UserManager.GetUsers(id);
        return user is not null ? Ok(user) : NotFound();
    }
    [HttpPost]
    public IActionResult Create(User user)
    {
        UserManager.AddUsers(user);
        return StatusCode(201, user);
    }

    [HttpPut]
    public IActionResult Update(User user)
    {
        UserManager.AddUsers(user);
        return StatusCode(201, user);
    }

    [HttpDelete("id:int")]
    public IActionResult Delete(int id)
    {
        return UserManager.GetUsers(id) is null ? NotFound() : StatusCode(201);
    }

}





