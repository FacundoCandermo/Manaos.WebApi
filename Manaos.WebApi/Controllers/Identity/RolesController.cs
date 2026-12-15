using Manaos.Application.Dtos.Identity.Rol;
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
    public class RolesController : ControllerBase
    {
        private readonly ILogger<RolesController> _logger;
        private readonly RoleManager<Role> _roleManager;
        private readonly UserManager<User> _userManager;
        public RolesController(
            ILogger<RolesController> logger
            , RoleManager<Role> roleManager
            , UserManager<User> userManager)
        {
            _logger = logger;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            var roles = _roleManager.Roles.OrderBy(r => r.Name).ToList();
            var respuesta = new List<RolResponseDto>();
            foreach (var rol in roles)
            {
                respuesta.Add(await MapearAsync(rol));
            }
            return Ok(respuesta);
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var rol = await _roleManager.FindByIdAsync(Id.Value.ToString());
            if (rol is null)
            { return NotFound(); }
            return Ok(await MapearAsync(rol));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(RolRequestDto rolRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var nombre = rolRequestDto.Nombre.Trim();
            if (await _roleManager.RoleExistsAsync(nombre))
            { return BadRequest("Ya existe un rol con ese nombre."); }
            var rol = new Role { Name = nombre };
            var resultado = await _roleManager.CreateAsync(rol);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok(rol.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(Guid? Id, RolRequestDto rolRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var rol = await _roleManager.FindByIdAsync(Id.Value.ToString());
            if (rol is null)
            { return NotFound(); }
            if (rol.Name == IdentityInicial.RolAdministrador)
            { return BadRequest("El rol Administrador no se puede modificar."); }
            var nombre = rolRequestDto.Nombre.Trim();
            var existente = await _roleManager.FindByNameAsync(nombre);
            if (existente != null && existente.Id != rol.Id)
            { return BadRequest("Ya existe un rol con ese nombre."); }
            var resultado = await _roleManager.SetRoleNameAsync(rol, nombre);
            if (resultado.Succeeded)
            {
                resultado = await _roleManager.UpdateAsync(rol);
            }
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(Guid? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            var rol = await _roleManager.FindByIdAsync(Id.Value.ToString());
            if (rol is null)
            { return NotFound(); }
            if (rol.Name == IdentityInicial.RolAdministrador)
            { return BadRequest("El rol Administrador no se puede eliminar."); }
            var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name!);
            if (usuarios.Count > 0)
            { return BadRequest("No se puede eliminar el rol porque tiene usuarios asignados."); }
            var resultado = await _roleManager.DeleteAsync(rol);
            if (!resultado.Succeeded)
            { return BadRequest(resultado.Errors.Select(e => e.Description).ToList()); }
            return Ok();
        }

        private async Task<RolResponseDto> MapearAsync(Role rol)
        {
            var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name!);
            return new RolResponseDto
            {
                Id = rol.Id,
                Nombre = rol.Name!,
                CantidadUsuarios = usuarios.Count
            };
        }
    }
}
