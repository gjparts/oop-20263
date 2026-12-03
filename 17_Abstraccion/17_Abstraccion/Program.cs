namespace _17_Abstraccion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Rectangulo r1 = new Rectangulo(5, 7);
            Console.WriteLine($"Area de r1: {r1.CalcularArea()}");
            Console.WriteLine($"Perimetro de r1: {r1.CalcularPerimetro()}");

            Console.WriteLine("----------------------------");
            Circulo c1 = new Circulo(9.2);
            Console.WriteLine($"Area de c1: {c1.CalcularArea()}");
            Console.WriteLine($"Perimetro de c1: {c1.CalcularPerimetro()}");

            Console.WriteLine("----------------------------");
            TrianguloEquilatero t1 = new TrianguloEquilatero(3, 4);
            Console.WriteLine($"Area de t1: {t1.CalcularArea()}");
            Console.WriteLine($"Perimetro de t1: {t1.CalcularPerimetro()}");

            //No olviden que Figura es compatible con cualquiera de sus hijos:
            Console.WriteLine("----------------------------");
            Figura f1 = c1;
            Console.WriteLine($"Area de f1: {f1.CalcularArea()}");
            Console.WriteLine($"Perimetro de f1: {f1.CalcularPerimetro()}");

            //Todo el codigo anterior se pudo haber optimizado con una coleccion
            Figura[] coleccion = { r1, c1, t1, f1 };
            foreach(Figura item in coleccion)
            {
                Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++");
                Console.WriteLine($"Area de {item.Nombre}: {item.CalcularArea()}");
                Console.WriteLine($"Perimetro de {item.Nombre}: {item.CalcularPerimetro()}");
            }
        }
    }
}
