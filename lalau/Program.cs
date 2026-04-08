using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lalau
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float idadealuno, maioridade, p18anosoumais, quantialuno;
            maioridade = float.MinValue; p18anosoumais = 0;quantialuno= 0;
            char continuar;

            do
            {
                quantialuno++;
                Console.WriteLine("escreva da idade do seu aluno");
                idadealuno = float.Parse(Console.ReadLine());
                if (idadealuno > maioridade)
                {
                    maioridade = idadealuno;
                }
                if (idadealuno >=18)
                { p18anosoumais++; }
                Console.WriteLine("deseja continuar? digite 1 para sim e 2 para não");
                continuar = char.Parse(Console.ReadLine());
                
                if (continuar != '1')
                { Console.Clear();
                    Console.WriteLine("----resultados----");
                }

                


            } while (continuar == '1');
            p18anosoumais = (p18anosoumais / quantialuno) * 100;
            Console.WriteLine($"quantida de alunos: {quantialuno}");
            Console.WriteLine($"maior idade: {maioridade} \n porcentagem com 18 ou mais; {p18anosoumais:F1}%");


        }
    }
}
