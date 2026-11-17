using AutoMapper;
using Manaos.Application;
using Manaos.Application.Dtos.Producto;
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
    public class ProductosController : ControllerBase
    {
        private readonly ILogger<ProductosController> _logger;
        private readonly IApplication<Producto> _producto;
        private readonly IApplication<CategoriaProducto> _categoria;
        private readonly IApplication<StockBodega> _stockBodega;
        private readonly IApplication<MovimientoStock> _movimientoStock;
        private readonly IApplication<DetallePedido> _detallePedido;
        private readonly IApplication<DetalleOrdenCompra> _detalleOrdenCompra;
        private readonly IApplication<DetalleSolicitudReposicion> _detalleSolicitudReposicion;
        private readonly IMapper _mapper;
        public ProductosController(
            ILogger<ProductosController> logger
            , IApplication<Producto> producto
            , IApplication<CategoriaProducto> categoria
            , IApplication<StockBodega> stockBodega
            , IApplication<MovimientoStock> movimientoStock
            , IApplication<DetallePedido> detallePedido
            , IApplication<DetalleOrdenCompra> detalleOrdenCompra
            , IApplication<DetalleSolicitudReposicion> detalleSolicitudReposicion
            , IMapper mapper)
        {
            _logger = logger;
            _producto = producto;
            _categoria = categoria;
            _stockBodega = stockBodega;
            _movimientoStock = movimientoStock;
            _detallePedido = detallePedido;
            _detalleOrdenCompra = detalleOrdenCompra;
            _detalleSolicitudReposicion = detalleSolicitudReposicion;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_mapper.Map<IList<ProductoResponseDto>>(_producto.GetAll()));
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            Producto producto = _producto.GetById(Id.Value);
            if (producto is null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<ProductoResponseDto>(producto));
        }

        [HttpPost]
        public async Task<IActionResult> Crear(ProductoRequestDto productoRequestDto)
        {
            if (!ModelState.IsValid)
            { return BadRequest(); }
            if (_categoria.GetById(productoRequestDto.IdCategoriaProducto) is null)
            { return BadRequest("La categoría indicada no existe."); }
            try
            {
                var producto = _mapper.Map<Producto>(productoRequestDto);
                _producto.Save(producto);
                return Ok(producto.Id);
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
        public async Task<IActionResult> Editar(int? Id, ProductoRequestDto productoRequestDto)
        {
            if (!Id.HasValue)
            { return BadRequest(); }
            if (!ModelState.IsValid)
            { return BadRequest(); }
            Producto productoBack = _producto.GetById(Id.Value);
            if (productoBack is null)
            { return NotFound(); }
            if (_categoria.GetById(productoRequestDto.IdCategoriaProducto) is null)
            { return BadRequest("La categoría indicada no existe."); }
            try
            {
                _mapper.Map(productoRequestDto, productoBack);
                _producto.Save(productoBack);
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
            Producto productoBack = _producto.GetById(Id.Value);
            if (productoBack is null)
            { return NotFound(); }
            int id = productoBack.Id;
            if (_stockBodega.GetAll().Any(s => s.IdProducto == id))
            { return BadRequest("No se puede eliminar el producto porque tiene stock cargado en alguna bodega."); }
            if (_movimientoStock.GetAll().Any(m => m.IdProducto == id))
            { return BadRequest("No se puede eliminar el producto porque tiene movimientos de stock asociados."); }
            if (_detallePedido.GetAll().Any(d => d.IdProducto == id))
            { return BadRequest("No se puede eliminar el producto porque está en algún pedido."); }
            if (_detalleOrdenCompra.GetAll().Any(d => d.IdProducto == id))
            { return BadRequest("No se puede eliminar el producto porque está en alguna orden de compra."); }
            if (_detalleSolicitudReposicion.GetAll().Any(d => d.IdProducto == id))
            { return BadRequest("No se puede eliminar el producto porque está en alguna solicitud de reposición."); }
            try
            {
                _producto.Delete(id);
                return Ok();
            }
            catch (DbUpdateException)
            {
                return BadRequest("No se pudo eliminar por datos relacionados.");
            }
        }
    }
}
