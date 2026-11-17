using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.OrdenCompra;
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
    public class OrdenesCompraController : ControllerBase
    {
        private readonly ILogger<OrdenesCompraController> _logger;
        private readonly IApplication<OrdenCompra> _ordenCompra;
        private readonly IApplication<Proveedor> _proveedor;
        private readonly IApplication<Bodega> _bodega;
        private readonly IApplication<DetalleOrdenCompra> _detalleOrdenCompra;
        private readonly IMapper _mapper;
        public OrdenesCompraController(
            ILogger<OrdenesCompraController> logger
            , IApplication<OrdenCompra> ordenCompra
            , IApplication<Proveedor> proveedor
            , IApplication<Bodega> bodega
            , IApplication<DetalleOrdenCompra> detalleOrdenCompra
            , IMapper mapper)
        {
            _logger = logger;
            _ordenCompra = ordenCompra;
            _proveedor = proveedor;
            _bodega = bodega;
            _detalleOrdenCompra = detalleOrdenCompra;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<OrdenCompraResponseDto>>(_ordenCompra.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            OrdenCompra ordenCompra = _ordenCompra.GetById(Id.Value);
            if (ordenCompra is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<OrdenCompraResponseDto>(ordenCompra));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(OrdenCompraRequestDto ordenCompraRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(ordenCompraRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var ordenCompra = _mapper.Map<OrdenCompra>(ordenCompraRequestDto);
                _ordenCompra.Save(ordenCompra);
                return Ok(ordenCompra.Id);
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
        public async Task<IActionResult> Editar(int? Id, OrdenCompraRequestDto ordenCompraRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            OrdenCompra ordenCompraBack = _ordenCompra.GetById(Id.Value);
            if (ordenCompraBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(ordenCompraRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                _mapper.Map(ordenCompraRequestDto, ordenCompraBack);
                _ordenCompra.Save(ordenCompraBack);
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
            OrdenCompra ordenCompraBack = _ordenCompra.GetById(Id.Value);
            if (ordenCompraBack is null)
            { return NotFound(); }
            if (_detalleOrdenCompra.GetAll().Any(d => d.IdOrdenCompra == ordenCompraBack.Id))
            { return BadRequest("Eliminá primero los productos del detalle."); }
            try
            {
                _ordenCompra.Delete(ordenCompraBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(OrdenCompraRequestDto dto)
        {
            if (_proveedor.GetById(dto.IdProveedor) is null)
            { return "El proveedor indicado no existe."; }
            if (_bodega.GetById(dto.IdBodegaDestino) is null)
            { return "La bodega de destino indicada no existe."; }
            return null;
        }
    }
}
