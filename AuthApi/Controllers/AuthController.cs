using System.Collections.Generic;
using System.Linq;
using AuthApi;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    // Usuarios simulados aqui se deberia de conectar a una BBDD me imagino usando fecth como en javasxcript
    private static List<User> users = new List<User>
    {
        new User { Email = "sergio.amador.ext@inetum.com", Password = "sergio12" },
        new User { Email = "user@example.com", Password = "58963214" }
    };

    [HttpPost("login")]
    public IActionResult Login([FromBody] User loginData)
    {
        var user = users.FirstOrDefault(u => u.Email == loginData.Email && u.Password == loginData.Password);
        if (user == null)
        {
            return Unauthorized(new { message = "Email o contraseña incorrecta" });
        }
        // En un caso real devolverías token JWT, pero aquí solo OK.
        return Ok(new { message = "Login exitoso" });
    }
}
