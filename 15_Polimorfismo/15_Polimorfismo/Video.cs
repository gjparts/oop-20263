using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_Polimorfismo
{
    public class Video : Media
    {
        //Propiedades
        public string Codec {  get; set; }
        public int Chapters { get; set; }
        public string[] Audio {  get; set; }
        public List<Subtitle> Subtitles { get; set; }

        //Constructor
        public Video(string name, int size, string type, string extension, DateTime creationDate,
            Author author, int duration, string codec, int chapters, string[] audio,
            List<Subtitle> subtitles)
            :base(name, size, type, extension, creationDate, author, duration)
        {
            this.Codec = codec;
            this.Chapters = chapters;
            this.Audio = audio;
            this.Subtitles = subtitles;
        }

        //Metodos
        public override void Print()
        {
            base.Print(); //override parcial
            Console.WriteLine($"Codec: {this.Codec}");
            Console.WriteLine($"Number of chapters: {this.Chapters}");
            //pistas de audio
            if(this.Audio != null)
            {
                if(this.Audio.Length > 0)
                {
                    Console.WriteLine("Audio tracks:");
                    foreach(string item in this.Audio)
                    {
                        Console.WriteLine($"\t* {item}");
                    }
                }
            }
            //subtitulos
            if(this.Subtitles != null)
            {
                if(this.Subtitles.Count > 0)
                {
                    Console.WriteLine("Subtitles:");
                    foreach(Subtitle item in this.Subtitles)
                    {
                        Console.WriteLine($"\t* {item.Language}");
                    }
                }
            }
        }
    }
}
