using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.Proveedor;
using Manaos.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Manaos.WebApi.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedoresController : ControllerBase
    {
        private readonly ILogger<ProveedoresController> _logger;
        private readonly IApplication<Proveedor> _proveedor;
        private readonly IApplication<OrdenCompra> _ordenCompra;
        private readonly IMapper _mapper;
        public ProveedoresController(
            ILogger<ProveedoresController> logger
            , IApplication<Proveedor> proveedor
            , IApplication<OrdenCompra> ordenCompra
            , IMapper mapper)
        {
            _logger = logger;
            _proveedor = proveedor;
            _ordenCompra = ordenCompra;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<ProveedorResponseDto>>(_proveedor.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            Proveedor proveedor = _proveedor.GetById(Id.Value);
            if (proveedor is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<ProveedorResponseDto>(proveedor));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ProveedorRequestDto proveedorRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            try
            {
                var proveedor = _mapper.Map<Proveedor>(proveedorRequestDto);
                _proveedor.Save(proveedor);
                return Ok(proveedor.Id);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo guardar por datos relacionados inválidos.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, ProveedorRequestDto proveedorRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            Proveedor proveedorBack = _proveedor.GetById(Id.Value);
            if (proveedorBack is null)
            { return NotFound(); }
            try
            {
                _mapper.Map(proveedorRequestDto, proveedorBack);
                _proveedor.Save(proveedorBack);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo guardar por datos relacionados inválidos.");
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            Proveedor proveedorBack = _proveedor.GetById(Id.Value);
            if (proveedorBack is null)
            { return NotFound(); }
            if (_ordenCompra.GetAll().Any(o => o.IdProveedor == proveedorBack.Id))
            { return BadRequest("No se puede eliminar el proveedor porque tiene órdenes de compra asociadas."); }
            try
            {
                _proveedor.Delete(proveedorBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
