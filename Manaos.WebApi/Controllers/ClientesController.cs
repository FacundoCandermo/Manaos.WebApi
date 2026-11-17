using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.Cliente;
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
    public class ClientesController : ControllerBase
    {
        private readonly ILogger<ClientesController> _logger;
        private readonly IApplication<Cliente> _cliente;
        private readonly IApplication<Pedido> _pedido;
        private readonly IMapper _mapper;
        public ClientesController(
            ILogger<ClientesController> logger
            , IApplication<Cliente> cliente
            , IApplication<Pedido> pedido
            , IMapper mapper)
        {
            _logger = logger;
            _cliente = cliente;
            _pedido = pedido;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<ClienteResponseDto>>(_cliente.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            Cliente cliente = _cliente.GetById(Id.Value);
            if (cliente is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<ClienteResponseDto>(cliente));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ClienteRequestDto clienteRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            try
            {
                var cliente = _mapper.Map<Cliente>(clienteRequestDto);
                _cliente.Save(cliente);
                return Ok(cliente.Id);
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
        public async Task<IActionResult> Editar(int? Id, ClienteRequestDto clienteRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            Cliente clienteBack = _cliente.GetById(Id.Value);
            if (clienteBack is null)
            { return NotFound(); }
            try
            {
                _mapper.Map(clienteRequestDto, clienteBack);
                _cliente.Save(clienteBack);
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
            Cliente clienteBack = _cliente.GetById(Id.Value);
            if (clienteBack is null)
            { return NotFound(); }
            if (_pedido.GetAll().Any(p => p.IdCliente == clienteBack.Id))
            { return BadRequest("No se puede eliminar el cliente porque tiene pedidos asociados."); }
            try
            {
                _cliente.Delete(clienteBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
