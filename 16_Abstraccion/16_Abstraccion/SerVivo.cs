using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16_Abstraccion
{
    /*Una clase abstracta es aquella utilizada como plantilla
     para ser heredada y que sirva como modelo para otras clases.
    Esto ocurre a traves de las estandarizacion de metodos los cuales
    se vuelven obligagorios de implementar en los hijos.*/
    public abstract class SerVivo //lleva la clausula abstract
    {
        //Propiedades
        public string Especie { get; set; }

        //Constructor
        public SerVivo(string especie)
        {
            this.Especie = especie;
        }

        //Metodos
        //Metodos abstractos: son metodos que no llevan definicion
        //unicamente llevan la firma, tambien se les conoce como prototipos
        public abstract void Hablar();
        public abstract void Desplazarse();
        public abstract void Alimentarse();
        public abstract void Dormir();

        //Metodos concretos: son los metodos normales de toda la vida
        //o sea aquellos que no son abstractos
        public void Vivir()
        {
            //por ejemplo este metodo va a depender de los metodos abstractos
            this.Hablar();
            this.Desplazarse();
            this.Alimentarse();
            this.Dormir();
        }

        /*Algunas clases abstractas tienen un metodo conocido
         como metodo de instanciacion, el cual permite instanciar
        un nuevo objeto de la clase abstracta; pero cuyo tipo de dato
        es el de alguna de clases compatiables con ella o sea alguna
        de sus clases hijas.*/
        public static SerVivo GetInstance()
        {
            //por ejemplo podemos hacer que GetInstance nos devuelva 
            //Gato o Humano dependiendo de la hora del dia
            if( DateTime.Now.Hour >= 12 )
                return new Gato("Sin apodo");
            else
                return new Humano("Sin nombre");
        }

        //Metodos estaticos: se pueden utilizar sin necesidad de
        //instanciar un nuevo objeto SerVivo
        //la clausula static indica que cuando se ejecuta el programa
        //estos metodos ya estan disponibles desde una direccion de memoria
        //fija.
        public static void Saludar()
        {
            Console.WriteLine("Saludos desde un metodo estatico");
        }
        public static double FormulaCuadratica(double a, double b, double c)
        {
            if (a == 0) //guard clause
                throw new ArgumentException("a debe ser diferente de cero");

            double discriminante = Math.Pow(b, 2) - 4 * a * c;
            if (discriminante < 0) //guard clause
                throw new ArgumentException("discriminante negativo, no se puede");

            return (-b + Math.Sqrt(discriminante)) / (2 * a);
        }
    }
}
