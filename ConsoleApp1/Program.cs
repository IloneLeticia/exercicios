using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float valorVenda; char continuar; float soma, media, mediaparcial, maior, menor, vendasVIP; int quantia;

            soma = 0; maior = float.MinValue; menor = float.MaxValue; vendasVIP = 0; quantia = 0;

            do
            {
                quantia++;
                Console.WriteLine("insira o valor da venda:");
                valorVenda = float.Parse(Console.ReadLine());

                if (valorVenda >= 100)
                { vendasVIP++; }

                if (valorVenda > maior)
                { maior = valorVenda; }

                if (valorVenda < menor)
                { menor = valorVenda; }

                soma = soma + valorVenda;
                mediaparcial = soma / quantia;

                Console.WriteLine($"media parcial: R${mediaparcial:F2}");
                Console.WriteLine("deseja continuar? digite 1 para sim e 0 para não");
                continuar = char.Parse(Console.ReadLine());
                if (continuar != '1')
                {
                    Console.Clear();
                    Console.WriteLine("------resultados------");
                }
            }
            while (continuar == '1');
            media = soma / quantia;
            vendasVIP = (vendasVIP / quantia) * 100;
            Console.WriteLine($" media de valor:R${media:F2}\n" +
                $" menor valor:R${menor:F2} \n" +
                $" maior valor:R${maior:F2} \n" +
                $" quantidade de vendas {quantia} \n" +
                $" vendas VIP:{vendasVIP:F2}%");
















        }
    }
}
