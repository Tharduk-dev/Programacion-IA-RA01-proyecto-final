using App.api.Services;
using App.Models.Endpoints;
using App.Models.Models;
using App.Repositorio.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace App.api.Controllers;

[ApiController]
[Route(ApiRoutes.Auth.Prefix)]
public class AuthController : ControllerBase
{
    private readonly JwtTokenService _jwtTokenService;
    private readonly UsuariosDataBaseRepository _usuariosRepository;
    private readonly IPasswordHasher<Usuarios> _passwordHasher;
    private readonly IConfiguration _configuration;

    //AuthController se va a encargar de registrar usuario ademas de comprobar su existencia
    public AuthController(JwtTokenService jwtTokenService, UsuariosDataBaseRepository usuariosRepository,
        IPasswordHasher<Usuarios> passwordHasher, IConfiguration configuration)
    {
        _jwtTokenService = jwtTokenService;
        _usuariosRepository = usuariosRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }
    
    [HttpPost(ApiRoutes.Auth.LoginEndpoint)]
    public IActionResult Login([FromBody] LoginRequest loginRequest)
    {
        //Buscar usuario en MySQL
        var usuario = _usuariosRepository.GetByName(
            loginRequest.Username.Trim()
        );

        //Si no existe fuera
        if (usuario == null)
            return Unauthorized("Usuario o contraseña incorrectos.");

        //Verificar contraseña
        var passwordResult = _passwordHasher.VerifyHashedPassword(usuario, usuario.Password, loginRequest.Password);

        //Si no es correcta fuera
        if (passwordResult == PasswordVerificationResult.Failed)
            return Unauthorized("Usuario o contraseña incorrectos.");

        //Generamos el token
        var userTokenResult = _jwtTokenService.GenerateToken(usuario.Name);
        
        //Gontamos la respuesta
        var res = new
        {
            token = userTokenResult.SecurityToken,
            expires = userTokenResult.Expires
        };
        
        return Ok(res);
    }
    
    [HttpGet(ApiRoutes.Auth.MeEndpoint)]
    [Authorize]
    public IActionResult Me()
    {
        //Recuperar el nombre del usuario desde el JWT
        var username = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                       ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(username))
            return Unauthorized("No se ha podido identificar al usuario.");

        //Buscar los datos del usuario en MySQL
        var usuario = _usuariosRepository.GetByName(username);

        if (usuario == null)
            return NotFound("Usuario no encontrado.");

        return Ok(new {usuario.Id, usuario.Name, usuario.StorageType});
    }

    //Registro de usuarios
    [HttpPost(ApiRoutes.Auth.RegisterEndpoint)]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        //Comprobar si el usuario ya existe
        if (_usuariosRepository.Exists(request.Name))
            return Conflict("El nombre de usuario ya está registrado.");

        //EF core permite usar un constructor sin parametros con las propiedades publicas
        var usuario = new Usuarios { Name = request.Name.Trim(), StorageType = "Memory" };

        //Generar hash de la contraseña
        usuario.Password = _passwordHasher.HashPassword(usuario, request.Password);

        _usuariosRepository.Insert(usuario);

        return Ok(new{usuario.Id, usuario.Name, Message = "Usuario registrado correctamente."});
    }
}
