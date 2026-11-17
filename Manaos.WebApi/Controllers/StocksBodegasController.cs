using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.StockBodega;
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
    public class StocksBodegasController : ControllerBase
    {
        private readonly ILogger<StocksBodegasController> _logger;
        private readonly IApplication<StockBodega> _stockBodega;
        private readonly IApplication<Producto> _producto;
        private readonly IApplication<Bodega> _bodega;
        private readonly IMapper _mapper;
        public StocksBodegasController(
            ILogger<StocksBodegasController> logger
            , IApplication<StockBodega> stockBodega
            , IApplication<Producto> producto
            , IApplication<Bodega> bodega
            , IMapper mapper)
        {
            _logger = logger;
            _stockBodega = stockBodega;
            _producto = producto;
            _bodega = bodega;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<StockBodegaResponseDto>>(_stockBodega.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            StockBodega stockBodega = _stockBodega.GetById(Id.Value);
            if (stockBodega is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<StockBodegaResponseDto>(stockBodega));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(StockBodegaRequestDto stockBodegaRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(stockBodegaRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var stockBodega = _mapper.Map<StockBodega>(stockBodegaRequestDto);
                _stockBodega.Save(stockBodega);
                return Ok(stockBodega.Id);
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
        public async Task<IActionResult> Editar(int? Id, StockBodegaRequestDto stockBodegaRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            StockBodega stockBodegaBack = _stockBodega.GetById(Id.Value);
            if (stockBodegaBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(stockBodegaRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                _mapper.Map(stockBodegaRequestDto, stockBodegaBack);
                _stockBodega.Save(stockBodegaBack);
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
            StockBodega stockBodegaBack = _stockBodega.GetById(Id.Value);
            if (stockBodegaBack is null)
            { return NotFound(); }
            try
            {
                _stockBodega.Delete(stockBodegaBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(StockBodegaRequestDto dto)
        {
            if (_producto.GetById(dto.IdProducto) is null)
            { return "El producto indicado no existe."; }
            if (_bodega.GetById(dto.IdBodega) is null)
            { return "La bodega indicada no existe."; }
            return null;
        }
    }
}
