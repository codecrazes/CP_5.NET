using GestaoEventos.Models;
using GestaoEventos.Services;
using GestaoEventos.Models;
using GestaoEventos.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEventosCulturais.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;
        private readonly JwtService _jwtService;

        public AuthController(UsuarioService usuarioService, JwtService jwtService)
        {
            _usuarioService = usuarioService;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Usuario usuario)
        {
            var user = await _usuarioService.GetByUsernameAsync(usuario.Username);
            if (user == null || user.Senha != usuario.Senha)
                return Unauthorized("Usuário ou senha inválidos.");

            var token = _jwtService.GenerateToken(user.Id, user.Username);
            return Ok(new { token });
        }
    }
}
