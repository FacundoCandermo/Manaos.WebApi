using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.SolicitudReposicion;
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
    public class SolicitudesReposicionController : ControllerBase
    {
        private readonly ILogger<SolicitudesReposicionController> _logger;
        private readonly IApplication<SolicitudReposicion> _solicitudReposicion;
        private readonly IApplication<DetalleSolicitudReposicion> _detalleSolicitudReposicion;
        private readonly IMapper _mapper;
        public SolicitudesReposicionController(
            ILogger<SolicitudesReposicionController> logger
            , IApplication<SolicitudReposicion> solicitudReposicion
            , IApplication<DetalleSolicitudReposicion> detalleSolicitudReposicion
            , IMapper mapper)
        {
            _logger = logger;
            _solicitudReposicion = solicitudReposicion;
            _detalleSolicitudReposicion = detalleSolicitudReposicion;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<SolicitudReposicionResponseDto>>(_solicitudReposicion.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            SolicitudReposicion solicitudReposicion = _solicitudReposicion.GetById(Id.Value);
            if (solicitudReposicion is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<SolicitudReposicionResponseDto>(solicitudReposicion));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(SolicitudReposicionRequestDto solicitudReposicionRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            try
            {
                var solicitudReposicion = _mapper.Map<SolicitudReposicion>(solicitudReposicionRequestDto);
                _solicitudReposicion.Save(solicitudReposicion);
                return Ok(solicitudReposicion.Id);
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
        public async Task<IActionResult> Editar(int? Id, SolicitudReposicionRequestDto solicitudReposicionRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            SolicitudReposicion solicitudReposicionBack = _solicitudReposicion.GetById(Id.Value);
            if (solicitudReposicionBack is null)
            { return NotFound(); }
            try
            {
                _mapper.Map(solicitudReposicionRequestDto, solicitudReposicionBack);
                _solicitudReposicion.Save(solicitudReposicionBack);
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
            SolicitudReposicion solicitudReposicionBack = _solicitudReposicion.GetById(Id.Value);
            if (solicitudReposicionBack is null)
            { return NotFound(); }
            if (_detalleSolicitudReposicion.GetAll().Any(d => d.IdSolicitudReposicion == solicitudReposicionBack.Id))
            { return BadRequest("Eliminá primero los productos del detalle."); }
            try
            {
                _solicitudReposicion.Delete(solicitudReposicionBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
