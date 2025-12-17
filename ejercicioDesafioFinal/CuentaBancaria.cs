using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioDesafioFinal
{
    class CuentaBancaria
    {
        //Atributos:
        private double saldo;
        private string cuenta;

        //Propiedades:
        public double Saldo
        {
            get { return saldo; }
        }
        public string Cuenta
        {
            get { return cuenta; }
        }
        
        //Constructor:
        public CuentaBancaria(string titular)
        {
            this.cuenta = titular;
            saldo = 0;
        }

        //Metodos:
        public void Depositar(double monto)
        {
            if (monto > 0)
            {
                saldo += monto;
                Console.WriteLine("Deposito exitoso.");
            }
            else
            {
                Console.WriteLine("Error. Monto incorrecto.");
            }

        }
        public void Retirar(double monto)
        {
            if (monto <= Saldo)
            {
                saldo -= monto;
                Console.WriteLine("Retiro exitoso.");
            }
            else
            {
                Console.WriteLine("Error. No hay suficientes fondos.");
            }
        }
        public void MostrarEstadoCuenta()
        {
            Console.WriteLine($"El titular es {cuenta}, su saldo actual es de ${saldo}.");
        }
    }
}
