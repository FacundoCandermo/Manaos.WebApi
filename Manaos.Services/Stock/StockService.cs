using Manaos.Application;
using Manaos.Entities;
using Manaos.Enums;

namespace Manaos.Services.Stock
{
    public interface IStockService
    {
        string? ValidarMovimiento(MovimientoStock? nuevo, MovimientoStock? anterior);
        void AplicarMovimiento(MovimientoStock nuevo, MovimientoStock? anterior);
        void RevertirMovimiento(MovimientoStock movimiento);
    }

    public class StockService : IStockService
    {
        private readonly IApplication<StockBodega> _stockBodega;

        public StockService(IApplication<StockBodega> stockBodega)
        {
            _stockBodega = stockBodega;
        }

        // Valida sin guardar: revierte el anterior (si hay) y aplica el nuevo (si hay)
        public string? ValidarMovimiento(MovimientoStock? nuevo, MovimientoStock? anterior)
        {
            if (nuevo is not null)
            {
                var errorDestino = ValidarBodegaDestino(nuevo);
                if (errorDestino is not null)
                {
                    return errorDestino;
                }
            }
            Calcular(nuevo, anterior, out var error);
            return error;
        }

        public void AplicarMovimiento(MovimientoStock nuevo, MovimientoStock? anterior)
        {
            Guardar(nuevo, anterior);
        }

        public void RevertirMovimiento(MovimientoStock movimiento)
        {
            Guardar(null, movimiento);
        }

        private string? ValidarBodegaDestino(MovimientoStock movimiento)
        {
            if (movimiento.Tipo == TipoMovimientoStock.Transferencia)
            {
                if (movimiento.IdBodegaDestino is null)
                {
                    return "Seleccioná la bodega de destino de la transferencia.";
                }
                if (movimiento.IdBodegaDestino == movimiento.IdBodega)
                {
                    return "La bodega de destino tiene que ser distinta de la de origen.";
                }
            }
            else if (movimiento.IdBodegaDestino is not null)
            {
                return "La bodega de destino solo se indica en las transferencias.";
            }
            return null;
        }

        private void Guardar(MovimientoStock? nuevo, MovimientoStock? anterior)
        {
            var resultado = Calcular(nuevo, anterior, out var error);
            if (error is not null)
            {
                throw new ArgumentException(error);
            }
            foreach (var item in resultado)
            {
                var stock = Buscar(item.Key.IdProducto, item.Key.IdBodega);
                if (stock is null)
                {
                    stock = new StockBodega { IdProducto = item.Key.IdProducto, IdBodega = item.Key.IdBodega };
                    stock.SetStockMinimo(0);
                    stock.SetStockMaximo(0);
                }
                stock.SetCantidad(item.Value!.Value);
                _stockBodega.Save(stock);
            }
        }

        // Devuelve la cantidad final de cada (producto, bodega) afectado; null = sin registro de stock
        private Dictionary<(int IdProducto, int IdBodega), int?> Calcular(MovimientoStock? nuevo, MovimientoStock? anterior, out string? error)
        {
            var cantidades = new Dictionary<(int IdProducto, int IdBodega), int?>();
            error = null;

            if (anterior is not null)
            {
                foreach (var (idBodega, efecto) in Efectos(anterior, revertir: true))
                {
                    error = Sumar(cantidades, anterior.IdProducto, idBodega, efecto, revertir: true);
                    if (error is not null) return cantidades;
                }
            }

            if (nuevo is not null)
            {
                if (nuevo.Tipo == TipoMovimientoStock.Ajuste)
                {
                    cantidades[(nuevo.IdProducto, nuevo.IdBodega)] = nuevo.Cantidad;
                }
                else
                {
                    foreach (var (idBodega, efecto) in Efectos(nuevo, revertir: false))
                    {
                        error = Sumar(cantidades, nuevo.IdProducto, idBodega, efecto, revertir: false);
                        if (error is not null) return cantidades;
                    }
                }
            }
            return cantidades;
        }

        // Cambios de cantidad por bodega. El Ajuste no se revierte, así que no tiene efecto al revertir
        private IEnumerable<(int IdBodega, int Efecto)> Efectos(MovimientoStock movimiento, bool revertir)
        {
            int signo = revertir ? -1 : 1;
            switch (movimiento.Tipo)
            {
                case TipoMovimientoStock.Ingreso:
                case TipoMovimientoStock.Devolucion:
                    yield return (movimiento.IdBodega, signo * movimiento.Cantidad);
                    break;
                case TipoMovimientoStock.Venta:
                    yield return (movimiento.IdBodega, -signo * movimiento.Cantidad);
                    break;
                case TipoMovimientoStock.Transferencia:
                    yield return (movimiento.IdBodega, -signo * movimiento.Cantidad);
                    if (movimiento.IdBodegaDestino.HasValue)
                    {
                        yield return (movimiento.IdBodegaDestino.Value, signo * movimiento.Cantidad);
                    }
                    break;
            }
        }

        private string? Sumar(Dictionary<(int IdProducto, int IdBodega), int?> cantidades, int idProducto, int idBodega, int efecto, bool revertir)
        {
            var clave = (idProducto, idBodega);
            if (!cantidades.ContainsKey(clave))
            {
                cantidades[clave] = Buscar(idProducto, idBodega)?.Cantidad;
            }
            int? actual = cantidades[clave];

            if (efecto >= 0)
            {
                cantidades[clave] = (actual ?? 0) + efecto;
                return null;
            }

            if (actual is null || actual.Value + efecto < 0)
            {
                int hay = actual ?? 0;
                return revertir
                    ? $"No se puede revertir el movimiento: el stock quedaría negativo (hay {hay} unidades)."
                    : $"Stock insuficiente: hay {hay} unidades";
            }
            cantidades[clave] = actual.Value + efecto;
            return null;
        }

        private StockBodega? Buscar(int idProducto, int idBodega)
        {
            return _stockBodega.GetAll().FirstOrDefault(s => s.IdProducto == idProducto && s.IdBodega == idBodega);
        }
    }
}
