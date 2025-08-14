using Microsoft.AspNetCore.Mvc;
using FullStackApi.DTOs;
using FullStackApi.Services;

namespace FullStackApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ServicoUsuarios _ServicoUsuarios;

        public AuthController(ServicoUsuarios ServicoUsuarios)
        {
            _ServicoUsuarios = ServicoUsuarios;
        }

        // Endpoint para cadastrar um novo usuário
        [HttpPost("usuarios")]
        public async Task<IActionResult> CadastrarUsuario([FromBody] CadastroUsuarioDto cadastroDto)
        {
            
            var usuario = await _ServicoUsuarios.CadastrarUsuario(cadastroDto);
            return CreatedAtAction(nameof(CadastrarUsuario), new { id = usuario.Id }, usuario);
            
        }
        // Endpoint para obter um usuário pelo ID
        [HttpGet("usuarios/{id}")]
        public async Task<IActionResult> GetUsuarioById(int id)
        {
            var usuario = await _ServicoUsuarios.GetUsuarioById(id);
            if (usuario == null) return NotFound(new { mensagem = "Usuário não encontrado" });
            return Ok(usuario);
        }

        // Endpoint para login de usuário
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var token = await _ServicoUsuarios.Login(loginDto);
            if (token == null) return Unauthorized(new { mensagem ="Email ou senha inválidos" });
            return Ok(new { token });
        }
    }
}