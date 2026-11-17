using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.Pedido;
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
    public class PedidosController : ControllerBase
    {
        private readonly ILogger<PedidosController> _logger;
        private readonly IApplication<Pedido> _pedido;
        private readonly IApplication<Cliente> _cliente;
        private readonly IApplication<Bodega> _bodega;
        private readonly IApplication<DetallePedido> _detallePedido;
        private readonly IMapper _mapper;
        public PedidosController(
            ILogger<PedidosController> logger
            , IApplication<Pedido> pedido
            , IApplication<Cliente> cliente
            , IApplication<Bodega> bodega
            , IApplication<DetallePedido> detallePedido
            , IMapper mapper)
        {
            _logger = logger;
            _pedido = pedido;
            _cliente = cliente;
            _bodega = bodega;
            _detallePedido = detallePedido;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<PedidoResponseDto>>(_pedido.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            Pedido pedido = _pedido.GetById(Id.Value);
            if (pedido is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<PedidoResponseDto>(pedido));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(PedidoRequestDto pedidoRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(pedidoRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var pedido = _mapper.Map<Pedido>(pedidoRequestDto);
                _pedido.Save(pedido);
                return Ok(pedido.Id);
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
        public async Task<IActionResult> Editar(int? Id, PedidoRequestDto pedidoRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            Pedido pedidoBack = _pedido.GetById(Id.Value);
            if (pedidoBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(pedidoRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                _mapper.Map(pedidoRequestDto, pedidoBack);
                _pedido.Save(pedidoBack);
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
            Pedido pedidoBack = _pedido.GetById(Id.Value);
            if (pedidoBack is null)
            { return NotFound(); }
            if (_detallePedido.GetAll().Any(d => d.IdPedido == pedidoBack.Id))
            { return BadRequest("Eliminá primero los productos del detalle."); }
            try
            {
                _pedido.Delete(pedidoBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(PedidoRequestDto dto)
        {
            if (_cliente.GetById(dto.IdCliente) is null)
            { return "El cliente indicado no existe."; }
            if (_bodega.GetById(dto.IdBodegaOrigen) is null)
            { return "La bodega de origen indicada no existe."; }
            return null;
        }
    }
}
