using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.CategoriaProducto;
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
    public class CategoriasController : ControllerBase
    {
        private readonly ILogger<CategoriasController> _logger;
        private readonly IApplication<CategoriaProducto> _categoria;
        private readonly IApplication<Producto> _producto;
        private readonly IMapper _mapper;
        public CategoriasController(
            ILogger<CategoriasController> logger
            , IApplication<CategoriaProducto> categoria
            , IApplication<Producto> producto
            , IMapper mapper)
        {
            _logger = logger;
            _categoria = categoria;
            _producto = producto;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<CategoriaProductoResponseDto>>(_categoria.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            CategoriaProducto categoria = _categoria.GetById(Id.Value);
            if (categoria is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<CategoriaProductoResponseDto>(categoria));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(CategoriaProductoRequestDto categoriaRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            try
            {
                var categoria = _mapper.Map<CategoriaProducto>(categoriaRequestDto);
                _categoria.Save(categoria);
                return Ok(categoria.Id);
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
        public async Task<IActionResult> Editar(int? Id, CategoriaProductoRequestDto categoriaRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            CategoriaProducto categoriaBack = _categoria.GetById(Id.Value);
            if (categoriaBack is null)
            { return NotFound(); }
            try
            {
                _mapper.Map(categoriaRequestDto, categoriaBack);
                _categoria.Save(categoriaBack);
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
            CategoriaProducto categoriaBack = _categoria.GetById(Id.Value);
            if (categoriaBack is null)
            { return NotFound(); }
            if (_producto.GetAll().Any(p => p.IdCategoriaProducto == categoriaBack.Id))
            { return BadRequest("No se puede eliminar la categoría porque tiene productos asociados."); }
            try
            {
                _categoria.Delete(categoriaBack.Id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
