using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_Abstraccion
{
    public class Circulo : Figura
    {
        //Propiedades
        public double Radio {  get; set; }

        //Constructor
        public Circulo(double radio) : base("Círculo")
        {
            this.Radio = radio;
        }

        //Metodos: implementar metodos abstractos
        public override double CalcularArea() => Math.PI * Math.Pow(this.Radio, 2);
        public override double CalcularPerimetro() => 2.0*Math.PI*this.Radio;
    }
}
