using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Abstraccion
{
    public class Humano : SerVivo
    {
        //Propiedades
        public string Nombre { get; set; }

        //Constructor
        public Humano(string nombre):base("Homo Sapiens")
        {
            this.Nombre = nombre;
        }

        //Metodos
        public override void Hablar() => Console.WriteLine("Habla en su idioma");
        public override void Desplazarse() => Console.WriteLine("Camina herguido");
        public override void Alimentarse() => Console.WriteLine("Come de todo");
        public override void Dormir() => Console.WriteLine("ZzZzZzZz");
    }
}
