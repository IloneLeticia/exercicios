using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace temperaturas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int contador = 0; float soma = 0, temperatura, menortemp = float.MaxValue;

            do
            {
                contador++;
                Console.WriteLine("insira a temperatura:");
                temperatura = float.Parse(Console.ReadLine());
                soma = soma + temperatura;
                if (temperatura < menortemp)
                {
                    menortemp = temperatura;
                }
            } while (contador < 10);
            Console.WriteLine($"soma das temperaturas:{soma}");
            Console.WriteLine($"menor tenperatura:{menortemp}C");


            }

    }
}

