using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.Bodega;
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
    public class BodegasController : ControllerBase
    {
        private readonly ILogger<BodegasController> _logger;
        private readonly IApplication<Bodega> _bodega;
        private readonly IApplication<StockBodega> _stockBodega;
        private readonly IApplication<MovimientoStock> _movimientoStock;
        private readonly IApplication<Pedido> _pedido;
        private readonly IApplication<OrdenCompra> _ordenCompra;
        private readonly IMapper _mapper;
        public BodegasController(
            ILogger<BodegasController> logger
            , IApplication<Bodega> bodega
            , IApplication<StockBodega> stockBodega
            , IApplication<MovimientoStock> movimientoStock
            , IApplication<Pedido> pedido
            , IApplication<OrdenCompra> ordenCompra
            , IMapper mapper)
        {
            _logger = logger;
            _bodega = bodega;
            _stockBodega = stockBodega;
            _movimientoStock = movimientoStock;
            _pedido = pedido;
            _ordenCompra = ordenCompra;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<BodegaResponseDto>>(_bodega.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            Bodega bodega = _bodega.GetById(Id.Value);
            if (bodega is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<BodegaResponseDto>(bodega));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(BodegaRequestDto bodegaRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            try
            {
                var bodega = _mapper.Map<Bodega>(bodegaRequestDto);
                _bodega.Save(bodega);
                if (bodega.EsPrincipal)
                { DesmarcarOtrasPrincipales(bodega.Id); }
                return Ok(bodega.Id);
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
        public async Task<IActionResult> Editar(int? Id, BodegaRequestDto bodegaRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            Bodega bodegaBack = _bodega.GetById(Id.Value);
            if (bodegaBack is null)
            { return NotFound(); }
            try
            {
                _mapper.Map(bodegaRequestDto, bodegaBack);
                _bodega.Save(bodegaBack);
                if (bodegaBack.EsPrincipal)
                { DesmarcarOtrasPrincipales(bodegaBack.Id); }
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

        private void DesmarcarOtrasPrincipales(int idBodegaPrincipal)
        {
            foreach (var otra in _bodega.GetAll().Where(b => b.Id != idBodegaPrincipal && b.EsPrincipal))
            {
                otra.SetEsPrincipal(false);
                _bodega.Save(otra);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            Bodega bodegaBack = _bodega.GetById(Id.Value);
            if (bodegaBack is null)
            { return NotFound(); }
            int id = bodegaBack.Id;
            if (_stockBodega.GetAll().Any(s => s.IdBodega == id))
            { return BadRequest("No se puede eliminar la bodega porque tiene stock cargado."); }
            if (_movimientoStock.GetAll().Any(m => m.IdBodega == id || m.IdBodegaDestino == id))
            { return BadRequest("No se puede eliminar la bodega porque tiene movimientos de stock asociados."); }
            if (_pedido.GetAll().Any(p => p.IdBodegaOrigen == id))
            { return BadRequest("No se puede eliminar la bodega porque tiene pedidos asociados."); }
            if (_ordenCompra.GetAll().Any(o => o.IdBodegaDestino == id))
            { return BadRequest("No se puede eliminar la bodega porque tiene órdenes de compra asociadas."); }
            try
            {
                _bodega.Delete(id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
