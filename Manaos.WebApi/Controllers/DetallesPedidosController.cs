using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.DetallePedido;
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
    public class DetallesPedidosController : ControllerBase
    {
        private readonly ILogger<DetallesPedidosController> _logger;
        private readonly IApplication<DetallePedido> _detallePedido;
        private readonly IApplication<Pedido> _pedido;
        private readonly IApplication<Producto> _producto;
        private readonly IMapper _mapper;
        public DetallesPedidosController(
            ILogger<DetallesPedidosController> logger
            , IApplication<DetallePedido> detallePedido
            , IApplication<Pedido> pedido
            , IApplication<Producto> producto
            , IMapper mapper)
        {
            _logger = logger;
            _detallePedido = detallePedido;
            _pedido = pedido;
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<DetallePedidoResponseDto>>(_detallePedido.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            DetallePedido detallePedido = _detallePedido.GetById(Id.Value);
            if (detallePedido is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<DetallePedidoResponseDto>(detallePedido));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(DetallePedidoRequestDto detallePedidoRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(detallePedidoRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var detallePedido = _mapper.Map<DetallePedido>(detallePedidoRequestDto);
                _detallePedido.Save(detallePedido);
                RecalcularTotal(detallePedido.IdPedido);
                return Ok(detallePedido.Id);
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
        public async Task<IActionResult> Editar(int? Id, DetallePedidoRequestDto detallePedidoRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            DetallePedido detallePedidoBack = _detallePedido.GetById(Id.Value);
            if (detallePedidoBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(detallePedidoRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                int idPedidoAnterior = detallePedidoBack.IdPedido;
                _mapper.Map(detallePedidoRequestDto, detallePedidoBack);
                _detallePedido.Save(detallePedidoBack);
                RecalcularTotal(detallePedidoBack.IdPedido);
                // Si el renglon cambio de pedido, tambien se recalcula el anterior
                if (idPedidoAnterior != detallePedidoBack.IdPedido)
                { RecalcularTotal(idPedidoAnterior); }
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
            DetallePedido detallePedidoBack = _detallePedido.GetById(Id.Value);
            if (detallePedidoBack is null)
            { return NotFound(); }
            try
            {
                int idPedido = detallePedidoBack.IdPedido;
                _detallePedido.Delete(detallePedidoBack.Id);
                RecalcularTotal(idPedido);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(DetallePedidoRequestDto dto)
        {
            if (_pedido.GetById(dto.IdPedido) is null)
            { return "El pedido indicado no existe."; }
            if (_producto.GetById(dto.IdProducto) is null)
            { return "El producto indicado no existe."; }
            return null;
        }

        // El total del pedido es la suma de los subtotales de sus renglones
        private void RecalcularTotal(int idPedido)
        {
            Pedido pedido = _pedido.GetById(idPedido);
            if (pedido is null)
            { return; }
            pedido.SetTotal(_detallePedido.GetAll().Where(d => d.IdPedido == idPedido).Sum(d => d.Subtotal));
            _pedido.Save(pedido);
        }
    }
}
