using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.MovimientoStock;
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
    public class MovimientosStockController : ControllerBase
    {
        private readonly ILogger<MovimientosStockController> _logger;
        private readonly IApplication<MovimientoStock> _movimientoStock;
        private readonly IApplication<Producto> _producto;
        private readonly IApplication<Bodega> _bodega;
        private readonly IMapper _mapper;
        public MovimientosStockController(
            ILogger<MovimientosStockController> logger
            , IApplication<MovimientoStock> movimientoStock
            , IApplication<Producto> producto
            , IApplication<Bodega> bodega
            , IMapper mapper)
        {
            _logger = logger;
            _movimientoStock = movimientoStock;
            _producto = producto;
            _bodega = bodega;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<MovimientoStockResponseDto>>(_movimientoStock.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            MovimientoStock movimientoStock = _movimientoStock.GetById(Id.Value);
            if (movimientoStock is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<MovimientoStockResponseDto>(movimientoStock));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(MovimientoStockRequestDto movimientoStockRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(movimientoStockRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var movimientoStock = _mapper.Map<MovimientoStock>(movimientoStockRequestDto);
                _movimientoStock.Save(movimientoStock);
                return Ok(movimientoStock.Id);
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
        public async Task<IActionResult> Editar(int? Id, MovimientoStockRequestDto movimientoStockRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            MovimientoStock movimientoStockBack = _movimientoStock.GetById(Id.Value);
            if (movimientoStockBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(movimientoStockRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                _mapper.Map(movimientoStockRequestDto, movimientoStockBack);
                _movimientoStock.Save(movimientoStockBack);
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
            MovimientoStock movimientoStockBack = _movimientoStock.GetById(Id.Value);
            if (movimientoStockBack is null)
            { return NotFound(); }
            try
            {
                _movimientoStock.Delete(movimientoStockBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(MovimientoStockRequestDto dto)
        {
            if (_producto.GetById(dto.IdProducto) is null)
            { return "El producto indicado no existe."; }
            if (_bodega.GetById(dto.IdBodega) is null)
            { return "La bodega indicada no existe."; }
            return null;
        }
    }
}
