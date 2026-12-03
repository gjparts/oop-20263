namespace _16_Abstraccion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*En C# y en JAVA no se puede instanciar un objeto a partir
             de una clase abstracta por medios tradicionales.*/

            //SerVivo ser1 = new SerVivo();

            //En cambio un hijo de una clase abstracta si puede ser instanciado:
            Gato gato1 = new Gato("Tinieblo");
            gato1.Vivir();
            //no olvide que tambien se puede llamar algun metodo por separado:
            gato1.Desplazarse();
            gato1.Dormir();

            Humano alguien = new Humano("Gerardo Portillo");
            alguien.Vivir();

            //prueba del metodo de instanciacion de SerVivo
            //dependiendo de la hora del dia imprimira cosas de Gato o de Humano
            Console.WriteLine("----------------------");
            SerVivo ser1 = SerVivo.GetInstance();
            ser1.Vivir();

            //una clase abstracta se puede utilizar para
            //crear una coleccion de objetos que son compatibles
            //entre ellos, por ejemplo todos los hijos de SerVivo
            //tienen siempre los mismos metodos
            List<SerVivo> seres = new List<SerVivo>();
            seres.Add(new Humano("Filomeno Colinas"));
            seres.Add(new Humano("Estevancito Maravilla"));
            seres.Add(new Gato("Misifus"));
            seres.Add(new Gato("Mandarino"));
            seres.Add(SerVivo.GetInstance()); //este depende de la hora del dia

            Console.WriteLine("--------------------------------");
            foreach(SerVivo item in seres)
            {
                Console.WriteLine("+++++++++++++++++++++++++");
                item.Vivir();
            }

            /*Recuerdan la clase Math?*/
            double x = Math.Pow(3, 4);
            Console.WriteLine(x);
            /*El metodo Pow de la clase Math es un metodo estatico
            ya que se puede utilizar sin necesidad de hacer una nueva
            instancia de la clase Math.
            Metodos como Pow, Sqrt, Floor, Ceil, Sin, Cos, Tan de la 
            clase Math son estaticos, a esta forma de llamar metodos
            se le conoce como Patron Singleton.*/

            //Haremos unos metodos estaticos en nuestra clase SerVivo
            //y los probaremos aqui
            SerVivo.Saludar();
            Console.WriteLine(SerVivo.FormulaCuadratica(1,4,1));
        }
    }
}
