using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Abstraccion
{
    public class Gato : SerVivo
    {
        //Propiedades
        public string Apodo { get; set; }

        //Constructor
        public Gato(string apodo) : base("Felino")
        {
            this.Apodo = apodo;
        }

        //Metodos
        //Implementacion de metodos abstractos (se les hace override total)
        public override void Alimentarse()
        {
            Console.WriteLine("Come croquetas o carne");
        }
        public override void Desplazarse()
        {
            Console.WriteLine("Camina sin hacer ruido");
        }
        public override void Hablar()
        {
            Console.WriteLine("Miau");
        }
        //recuerde que tambien puede usar funciones de flecha cuando solo es una instruccion
        public override void Dormir() => Console.WriteLine("ZZZ");
    }
}
