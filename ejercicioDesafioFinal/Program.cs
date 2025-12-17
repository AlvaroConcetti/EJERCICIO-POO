using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ejercicioDesafioFinal
{
    class Program
    {
        static void Main(string[] args)
        {
            CuentaBancaria cuentaBancaria1 = new CuentaBancaria("Alvaro Concetti");
            Auto auto1 = new Auto("Ford");
            Cliente cliente1 = new Cliente("Alvaro", 19, cuentaBancaria1, auto1);
            Producto atunCaro = new Producto("Atun La Campagnola", 3500);
            Producto atunBarato = new Producto("Atun Check", 1800, 25);

            int menu;
            Console.Write("MENU: Banco = 1 | Supermercado = 2 | Manejar = 3 | Salir = 0: ");
            menu = int.Parse(Console.ReadLine());

            while (menu != 0)
            {
                if (menu == 1)
                {
                    int accionBancaria;
                    Console.WriteLine($"\n--- Bienvenido {cliente1.Nombre}! ---");
                    Console.Write("ACCIONES BANCARIAS: Mostrar info = 1 | Ingresar dinero = 2 | Retirar dinero = 3 | Salir = 0: ");
                    accionBancaria = int.Parse(Console.ReadLine());

                    while (accionBancaria != 0)
                    {
                        if (accionBancaria == 1)
                        {
                            Console.WriteLine("\n--- ESTADO DE CUENTA ---");
                            cuentaBancaria1.MostrarEstadoCuenta();
                        }
                        else if (accionBancaria == 2)
                        {
                            Console.WriteLine("\n--- DEPOSITAR ---");
                            double montoDeposito;
                            Console.Write("Ingrese el monto a depositar: $");
                            montoDeposito = double.Parse(Console.ReadLine());
                            cuentaBancaria1.Depositar(montoDeposito);

                        }
                        else if (accionBancaria == 3)
                        {
                            Console.WriteLine("\n--- RETIRAR ---");
                            double montoRetiro;
                            Console.Write("Indique el monto a retirar: $");
                            montoRetiro = double.Parse(Console.ReadLine());
                            cuentaBancaria1.Retirar(montoRetiro);
                        }
                        Console.Write("\nACCIONES BANCARIAS: Mostrar info = 1 | Ingresar dinero = 2 | Retirar dinero = 3 | Salir = 0: ");
                        accionBancaria = int.Parse(Console.ReadLine());
                    }
                }
                if (menu == 2)
                {
                    int tipoAtun;
                    Console.Write("\nSUPERMERCADO: Mostrar info = 1 | Atun caro = 2 | Atun barato = 3 | Salir = 0: ");
                    tipoAtun = int.Parse(Console.ReadLine());

                    while (tipoAtun != 0)
                    {
                        if (tipoAtun == 1)
                        {
                            Console.WriteLine("\n--- Productos disponibles ---");
                            atunBarato.MostrarInfo();
                            atunCaro.MostrarInfo();
                        }
                        if (tipoAtun == 2)
                        {
                            Console.WriteLine("\n--- Selecciono: Atun La Campagnola ---");
                            cliente1.ComprarProducto(atunCaro, cuentaBancaria1);
                        }
                        else if (tipoAtun == 3)
                        {
                            Console.WriteLine("\n--- Selecciono: Atun Check ---");
                            cliente1.ComprarProducto(atunBarato, cuentaBancaria1);
                        }
                        Console.Write("\nSUPERMERCADO: Mostrar info = 1 | Atun caro = 2 | Atun barato = 3 | Salir = 0: ");
                        tipoAtun = int.Parse(Console.ReadLine());
                    }
                }
                if (menu == 3)
                {
                    int auto;
                    Console.Write("\nAUTO: Mostrar estado = 1 | Acelerar = 2 | Frenar = 3 | Salir = 0: ");
                    auto = int.Parse(Console.ReadLine());

                    while (auto != 0)
                    {
                        if (auto == 1)
                        {
                            Console.WriteLine("\n--- VEHICULO --- ");
                            auto1.Estado();
                        }
                        else if (auto == 2)
                        {
                            int acelerarAuto;
                            Console.WriteLine("\n--- ACELERAR ---");
                            Console.Write("Indique cuanto desea acelerar: ");
                            acelerarAuto = int.Parse(Console.ReadLine());
                            auto1.Acelerar(acelerarAuto);
                        }
                        else if (auto == 3)
                        {
                            int frenarAuto;
                            Console.WriteLine("\n--- FRENAR ---");
                            Console.Write("Indique cuanto desea frenar: ");
                            frenarAuto = int.Parse(Console.ReadLine());
                            auto1.Frenar(frenarAuto);
                        }
                        Console.Write("\nAUTO: Mostrar estado = 1 | Acelerar = 2 | Frenar = 3 | Salir = 0: ");
                        auto = int.Parse(Console.ReadLine());
                    }
                }
                Console.Write("\nMENU: Banco = 1 | Supermercado = 2 | Manejar = 3 | Salir = 0: ");
                menu = int.Parse(Console.ReadLine());
            }

        }
    }
}
