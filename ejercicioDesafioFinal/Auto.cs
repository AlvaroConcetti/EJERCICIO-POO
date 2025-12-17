using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ejercicioDesafioFinal
{
    class Auto
    {
        //Atributos:
        private string marcaAuto;
        private int velocidadAuto;
        
        //Propiedades:
        public string MarcaAuto { get { return marcaAuto; } }
        public int VelocidadAuto { get { return velocidadAuto; } }

        //Constructor:
        public Auto(string marca)
        {
            this.marcaAuto = marca;
            this.velocidadAuto = 0;
        }

        //Metodos:
        public void Acelerar(int acelerar)
        {
            if (acelerar < 0)
                Console.WriteLine("---> Error. Aceleracion incorrecta.");
            else
                velocidadAuto += acelerar;
        }
        public void Frenar(int frenar)
        {
            if (frenar < 0)
                Console.WriteLine("Error. Freno incorrecto.");
            else if (VelocidadAuto < frenar)
                velocidadAuto = 0;
            else
                velocidadAuto -= frenar;
        }
        public void Estado()
        {
            Console.WriteLine($"La marca es: {marcaAuto} y va a {velocidadAuto} km.");
        }
    }
}
