using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VentaDeProductos.Datos
{
    internal class DatosVentas
    {
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUni { get; set; }
        public decimal SubTotal 
        { 
            get { return Cantidad * PrecioUni; } 
        }

    }
}
