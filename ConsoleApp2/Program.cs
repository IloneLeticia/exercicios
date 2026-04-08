using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)

        {
            double pesokg,mediapeso ,continuar, maispesada,
                maisleve, pesosoma; int quantcaixa;
            quantcaixa = 0; pesosoma = 0;
            maisleve = double.MaxValue;
            maispesada = double.MinValue;
            do
            {
                quantcaixa++;
                Console.WriteLine("digite o peso da caixa:");
                pesokg = double.Parse(Console.ReadLine());
                pesosoma = pesosoma + pesokg;
                if
                 (pesokg > maispesada)
                {
                    maispesada = pesokg;
                }
                if (pesokg < maisleve)
                {
                    maisleve = pesokg;
                }

                Console.WriteLine("deseja continuar? digite zero(0) para não,um(1) para sim\nquantidade de caixas: "+quantcaixa);
                continuar = int.Parse(Console.ReadLine());

                
                if (continuar == 0)
                {
                    
                    Console.WriteLine("mais leve:" + maisleve + "\nmais pesada:" + maispesada);
                }
                }
            while (continuar != 0);
            mediapeso = pesosoma / quantcaixa;
            Console.WriteLine($"{mediapeso: F2}");





        }



    }
}
