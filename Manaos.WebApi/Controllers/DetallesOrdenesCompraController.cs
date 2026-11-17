using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.DetalleOrdenCompra;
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
    public class DetallesOrdenesCompraController : ControllerBase
    {
        private readonly ILogger<DetallesOrdenesCompraController> _logger;
        private readonly IApplication<DetalleOrdenCompra> _detalleOrdenCompra;
        private readonly IApplication<OrdenCompra> _ordenCompra;
        private readonly IApplication<Producto> _producto;
        private readonly IMapper _mapper;
        public DetallesOrdenesCompraController(
            ILogger<DetallesOrdenesCompraController> logger
            , IApplication<DetalleOrdenCompra> detalleOrdenCompra
            , IApplication<OrdenCompra> ordenCompra
            , IApplication<Producto> producto
            , IMapper mapper)
        {
            _logger = logger;
            _detalleOrdenCompra = detalleOrdenCompra;
            _ordenCompra = ordenCompra;
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<DetalleOrdenCompraResponseDto>>(_detalleOrdenCompra.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            DetalleOrdenCompra detalleOrdenCompra = _detalleOrdenCompra.GetById(Id.Value);
            if (detalleOrdenCompra is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<DetalleOrdenCompraResponseDto>(detalleOrdenCompra));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(DetalleOrdenCompraRequestDto detalleOrdenCompraRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(detalleOrdenCompraRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var detalleOrdenCompra = _mapper.Map<DetalleOrdenCompra>(detalleOrdenCompraRequestDto);
                _detalleOrdenCompra.Save(detalleOrdenCompra);
                RecalcularTotal(detalleOrdenCompra.IdOrdenCompra);
                return Ok(detalleOrdenCompra.Id);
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
        public async Task<IActionResult> Editar(int? Id, DetalleOrdenCompraRequestDto detalleOrdenCompraRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            DetalleOrdenCompra detalleOrdenCompraBack = _detalleOrdenCompra.GetById(Id.Value);
            if (detalleOrdenCompraBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(detalleOrdenCompraRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                int idOrdenCompraAnterior = detalleOrdenCompraBack.IdOrdenCompra;
                _mapper.Map(detalleOrdenCompraRequestDto, detalleOrdenCompraBack);
                _detalleOrdenCompra.Save(detalleOrdenCompraBack);
                RecalcularTotal(detalleOrdenCompraBack.IdOrdenCompra);
                // Si el renglon cambio de orden, tambien se recalcula la anterior
                if (idOrdenCompraAnterior != detalleOrdenCompraBack.IdOrdenCompra)
                { RecalcularTotal(idOrdenCompraAnterior); }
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
            DetalleOrdenCompra detalleOrdenCompraBack = _detalleOrdenCompra.GetById(Id.Value);
            if (detalleOrdenCompraBack is null)
            { return NotFound(); }
            try
            {
                int idOrdenCompra = detalleOrdenCompraBack.IdOrdenCompra;
                _detalleOrdenCompra.Delete(detalleOrdenCompraBack.Id);
                RecalcularTotal(idOrdenCompra);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(DetalleOrdenCompraRequestDto dto)
        {
            if (_ordenCompra.GetById(dto.IdOrdenCompra) is null)
            { return "La orden de compra indicada no existe."; }
            if (_producto.GetById(dto.IdProducto) is null)
            { return "El producto indicado no existe."; }
            return null;
        }

        // El total de la orden es la suma de los subtotales de sus renglones
        private void RecalcularTotal(int idOrdenCompra)
        {
            OrdenCompra ordenCompra = _ordenCompra.GetById(idOrdenCompra);
            if (ordenCompra is null)
            { return; }
            ordenCompra.SetTotal(_detalleOrdenCompra.GetAll().Where(d => d.IdOrdenCompra == idOrdenCompra).Sum(d => d.Subtotal));
            _ordenCompra.Save(ordenCompra);
        }
    }
}
