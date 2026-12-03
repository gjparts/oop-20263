using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_Abstraccion
{
    public class TrianguloEquilatero : Figura
    {
        //Propiedades
        public double Altura { get; set; }
        public double Base { get; set; }

        //Constructor
        public TrianguloEquilatero(double valorBase, double altura) : base("Triangulo Equilátero")
        {
            this.Altura = altura;
            this.Base = valorBase;
        }

        //Metodos: implementacion de metodos abstractos
        public override double CalcularArea() => 0.5 * this.Base * this.Altura;
        public override double CalcularPerimetro() => this.Base * 3.0;
    }
}
