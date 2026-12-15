using Manaos.Application.Dtos.Identity.User;
using Manaos.Entities.MicrosoftIdentity;
using Manaos.WebApi.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Manaos.WebApi.Controllers.Identity
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = IdentityInicial.RolAdministrador)]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly ILogger<UsuariosController> _logger;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        public UsuariosController(
            ILogger<UsuariosController> logger
            , UserManager<User> userManager
            , RoleManager<Role> roleManager)
        {
            _logger = logger;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            var usuarios = _userManager.Users.OrderBy(u => u.Apellidos).ThenBy(u => u.Nombres).ToList();
            var respuesta = new List<UsuarioResponseDto>();
            foreach (var usuario in usuarios)
            {
                respuesta.Add(await MapearAsync(usuario));
            }
            return Ok(respuesta);
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            return Ok(await MapearAsync(usuario));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(UsuarioRequestDto usuarioRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            if (string.IsNullOrWhiteSpace(usuarioRequestDto.Password))
            { return BadRequest("La contraseña es obligatoria."); }
            var errorRoles = await ValidarRolesAsync(usuarioRequestDto.Roles);
            if (errorRoles != null)
            { return BadRequest(errorRoles); }
            var email = usuarioRequestDto.Email.Trim();
            if (await _userManager.FindByEmailAsync(email) != null)
            { return BadRequest("Existe un usuario registrado con el mail " + email + "."); }

            var usuario = new User
            {
                Email = email,
                UserName = email.Substring(0, email.IndexOf('@')),
                Nombres = usuarioRequestDto.Nombres,
                Apellidos = usuarioRequestDto.Apellidos,
                FechaNacimiento = usuarioRequestDto.FechaNacimiento,
                EmailConfirmed = true
            };
            var resultado = await _userManager.CreateAsync(usuario, usuarioRequestDto.Password);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            resultado = await _userManager.AddToRolesAsync(usuario, usuarioRequestDto.Roles.Distinct());
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok(usuario.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(Guid? Id, UsuarioRequestDto usuarioRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            var errorRoles = await ValidarRolesAsync(usuarioRequestDto.Roles);
            if (errorRoles != null)
            { return BadRequest(errorRoles); }

            var rolesActuales = await _userManager.GetRolesAsync(usuario);
            var rolesNuevos = usuarioRequestDto.Roles.Distinct().ToList();
            var quitaAdministrador = rolesActuales.Contains(IdentityInicial.RolAdministrador)
                && !rolesNuevos.Contains(IdentityInicial.RolAdministrador);
            if (quitaAdministrador)
            {
                if (EsUsuarioLogueado(usuario))
                { return BadRequest("No podés quitarte el rol Administrador a vos mismo."); }
                if (await EsUltimoAdministradorAsync(usuario))
                { return BadRequest("No se puede quitar el rol al último administrador."); }
            }

            IdentityResult resultado;
            var email = usuarioRequestDto.Email.Trim();
            if (!string.Equals(usuario.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                var otro = await _userManager.FindByEmailAsync(email);
                if (otro != null && otro.Id != usuario.Id)
                { return BadRequest("Existe un usuario registrado con el mail " + email + "."); }
                resultado = await _userManager.SetEmailAsync(usuario, email);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
                usuario.EmailConfirmed = true;
            }

            usuario.Nombres = usuarioRequestDto.Nombres;
            usuario.Apellidos = usuarioRequestDto.Apellidos;
            usuario.FechaNacimiento = usuarioRequestDto.FechaNacimiento;
            resultado = await _userManager.UpdateAsync(usuario);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }

            var aQuitar = rolesActuales.Except(rolesNuevos).ToList();
            if (aQuitar.Count > 0)
            {
                resultado = await _userManager.RemoveFromRolesAsync(usuario, aQuitar);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            }
            var aAgregar = rolesNuevos.Except(rolesActuales).ToList();
            if (aAgregar.Count > 0)
            {
                resultado = await _userManager.AddToRolesAsync(usuario, aAgregar);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            }
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            if (EsUsuarioLogueado(usuario))
            { return BadRequest("No podés eliminar tu propio usuario."); }
            if (await EsUltimoAdministradorAsync(usuario))
            { return BadRequest("No se puede eliminar al último administrador."); }

            // Las relaciones de Identity no se borran en cascada: primero se quitan roles, claims y logins
            IdentityResult resultado;
            var roles = await _userManager.GetRolesAsync(usuario);
            if (roles.Count > 0)
            {
                resultado = await _userManager.RemoveFromRolesAsync(usuario, roles);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            }
            var claims = await _userManager.GetClaimsAsync(usuario);
            if (claims.Count > 0)
            {
                resultado = await _userManager.RemoveClaimsAsync(usuario, claims);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            }
            foreach (var login in await _userManager.GetLoginsAsync(usuario))
            {
                resultado = await _userManager.RemoveLoginAsync(usuario, login.LoginProvider, login.ProviderKey);
                if (!resultado.Succeeded)
                { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            }

            resultado = await _userManager.DeleteAsync(usuario);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        [HttpPut]
        [Route("CambiarPassword")]
        public async Task<IActionResult> CambiarPassword(Guid? Id, CambiarPasswordRequestDto cambiarPasswordRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
            var resultado = await _userManager.ResetPasswordAsync(usuario, token, cambiarPasswordRequestDto.PasswordNueva);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        [HttpPut]
        [Route("Bloquear")]
        public async Task<IActionResult> Bloquear(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            if (EsUsuarioLogueado(usuario))
            { return BadRequest("No podés bloquear tu propio usuario."); }
            if (await EsUltimoAdministradorAsync(usuario))
            { return BadRequest("No se puede bloquear al último administrador."); }
            var resultado = await _userManager.SetLockoutEnabledAsync(usuario, true);
            if (resultado.Succeeded)
            {
                resultado = await _userManager.SetLockoutEndDateAsync(usuario, DateTimeOffset.MaxValue);
            }
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        [HttpPut]
        [Route("Desbloquear")]
        public async Task<IActionResult> Desbloquear(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var usuario = await _userManager.FindByIdAsync(Id.Value.ToString());
            if (usuario is null)
            { return NotFound(); }
            var resultado = await _userManager.SetLockoutEndDateAsync(usuario, null);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        private async Task<string?> ValidarRolesAsync(List<string>? roles)
        {
            if (roles is null || roles.Count == 0)
            { return "El usuario debe tener al menos un rol."; }
            foreach (var rol in roles.Distinct())
            {
                if (!await _roleManager.RoleExistsAsync(rol))
                { return "El rol " + rol + " no existe."; }
            }
            return null;
        }

        // El Id del usuario logueado viene en el claim "Id" del token
        private bool EsUsuarioLogueado(User usuario)
        {
            var idLogueado = HttpContext.User.FindFirst("Id")?.Value;
            return idLogueado != null && string.Equals(idLogueado, usuario.Id.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        private async Task<bool> EsUltimoAdministradorAsync(User usuario)
        {
            if (!await _userManager.IsInRoleAsync(usuario, IdentityInicial.RolAdministrador))
            { return false; }
            var administradores = await _userManager.GetUsersInRoleAsync(IdentityInicial.RolAdministrador);
            return administradores.Count(a => a.Id != usuario.Id) == 0;
        }

        private async Task<UsuarioResponseDto> MapearAsync(User usuario)
        {
            return new UsuarioResponseDto
            {
                Id = usuario.Id,
                Nombres = usuario.Nombres,
                Apellidos = usuario.Apellidos,
                Email = usuario.Email ?? "",
                UserName = usuario.UserName ?? "",
                FechaNacimiento = usuario.FechaNacimiento?.ToString("yyyy-MM-dd"),
                Roles = await _userManager.GetRolesAsync(usuario),
                Bloqueado = usuario.LockoutEnd.HasValue && usuario.LockoutEnd.Value > DateTimeOffset.UtcNow
            };
        }
    }
}
