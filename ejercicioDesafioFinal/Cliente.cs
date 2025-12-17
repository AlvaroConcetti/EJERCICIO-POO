using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ejercicioDesafioFinal
{
    class Cliente
    {
        //Atributos;
        private string nombre;
        private int edad;
        private CuentaBancaria cuenta;
        private Auto auto;
        
        //Propiedades:
        public string Nombre { get { return nombre; } }
        public int Edad { get { return edad; } }
        public Auto Auto { get { return auto;} }     
        public CuentaBancaria Cuenta { get { return cuenta; } }

        //Constructor:
        public Cliente(string nombre, int edad, CuentaBancaria cuenta, Auto auto)
        {
            this.nombre = nombre;
            this.edad = edad;
            this.cuenta = cuenta;
            this.auto = auto;
        }

        //Metodos:
        public void Presentarse()
        {
            Console.WriteLine($"Hola mi nombre es {nombre} y tengo {edad} años.");
        }
        public void ComprarProducto(Producto p, CuentaBancaria c)
        {
            if (p.StockProducto > 0)
            {
                Console.WriteLine($"El precio del producto es: {p.PrecioProducto}");
                if (c.Saldo >= p.PrecioProducto)
                {
                    c.Retirar(p.PrecioProducto);
                    p.StockProducto --;
                    Console.WriteLine("Producto comprado exitosamente.");
                }
                else
                {
                    Console.WriteLine("Error. Saldo insuficiente.");
                }
            }
            else
            {
                Console.WriteLine("No hay stock disponible.");
            }
        }
        public void Conducir(int km)
        {
            auto.Acelerar(km);
            auto.Estado();
        }
    }
}
