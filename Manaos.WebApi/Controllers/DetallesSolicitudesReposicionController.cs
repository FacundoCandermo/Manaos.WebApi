using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.DetalleSolicitudReposicion;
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
    public class DetallesSolicitudesReposicionController : ControllerBase
    {
        private readonly ILogger<DetallesSolicitudesReposicionController> _logger;
        private readonly IApplication<DetalleSolicitudReposicion> _detalleSolicitudReposicion;
        private readonly IApplication<SolicitudReposicion> _solicitudReposicion;
        private readonly IApplication<Producto> _producto;
        private readonly IMapper _mapper;
        public DetallesSolicitudesReposicionController(
            ILogger<DetallesSolicitudesReposicionController> logger
            , IApplication<DetalleSolicitudReposicion> detalleSolicitudReposicion
            , IApplication<SolicitudReposicion> solicitudReposicion
            , IApplication<Producto> producto
            , IMapper mapper)
        {
            _logger = logger;
            _detalleSolicitudReposicion = detalleSolicitudReposicion;
            _solicitudReposicion = solicitudReposicion;
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<DetalleSolicitudReposicionResponseDto>>(_detalleSolicitudReposicion.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            DetalleSolicitudReposicion detalleSolicitudReposicion = _detalleSolicitudReposicion.GetById(Id.Value);
            if (detalleSolicitudReposicion is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<DetalleSolicitudReposicionResponseDto>(detalleSolicitudReposicion));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(DetalleSolicitudReposicionRequestDto detalleSolicitudReposicionRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            var error = ValidarRelaciones(detalleSolicitudReposicionRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                var detalleSolicitudReposicion = _mapper.Map<DetalleSolicitudReposicion>(detalleSolicitudReposicionRequestDto);
                _detalleSolicitudReposicion.Save(detalleSolicitudReposicion);
                return Ok(detalleSolicitudReposicion.Id);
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
        public async Task<IActionResult> Editar(int? Id, DetalleSolicitudReposicionRequestDto detalleSolicitudReposicionRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            DetalleSolicitudReposicion detalleSolicitudReposicionBack = _detalleSolicitudReposicion.GetById(Id.Value);
            if (detalleSolicitudReposicionBack is null)
            { return NotFound(); }
            var error = ValidarRelaciones(detalleSolicitudReposicionRequestDto);
            if (error is not null)
            { return BadRequest(error); }
            try
            {
                _mapper.Map(detalleSolicitudReposicionRequestDto, detalleSolicitudReposicionBack);
                _detalleSolicitudReposicion.Save(detalleSolicitudReposicionBack);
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
            DetalleSolicitudReposicion detalleSolicitudReposicionBack = _detalleSolicitudReposicion.GetById(Id.Value);
            if (detalleSolicitudReposicionBack is null)
            { return NotFound(); }
            try
            {
                _detalleSolicitudReposicion.Delete(detalleSolicitudReposicionBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }

        private string? ValidarRelaciones(DetalleSolicitudReposicionRequestDto dto)
        {
            if (_solicitudReposicion.GetById(dto.IdSolicitudReposicion) is null)
            { return "La solicitud de reposición indicada no existe."; }
            if (_producto.GetById(dto.IdProducto) is null)
            { return "El producto indicado no existe."; }
            return null;
        }
    }
}
