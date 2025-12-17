using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioDesafioFinal
{
    class Producto
    {
        //Atributos;
        private string nombreProducto;
        private double precioProducto;
        private int stockProducto;

        //Propiedades:
        public string NombreProducto
        {
            get { return nombreProducto; }
            set { nombreProducto = value; }
        }
        public double PrecioProducto
        {
            get { return precioProducto; }
            set { precioProducto = value; }
        }
        public int StockProducto
        {
            get { return stockProducto; }
            set { stockProducto = value; }
        }
        //Constructores:
        public Producto(string nombre, double precio)
        {
            nombreProducto = nombre;
            precioProducto = precio;
            stockProducto = 0;
        }
        public Producto(string nombre, double precio, int stock)
        {
            nombreProducto = nombre;
            precioProducto = precio;
            stockProducto = stock;
        }

        //Sobrecarga constructor:
        public Producto()
        {
        }

        //Metodos:
        public void MostrarInfo()
        {
            if (stockProducto == 0)
            {
                Console.WriteLine($"El producto es {nombreProducto}, su precio es ${precioProducto} y no hay stock.");
            }
            else
            {
                Console.WriteLine($"El producto es {nombreProducto}, su precio es ${precioProducto} y hay {stockProducto} en stock.");
            }
        }
    }
}
