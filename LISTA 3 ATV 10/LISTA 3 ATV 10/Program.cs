using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LISTA_3_ATV_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valor, soma = 0, maior = 0;

            for (int i = 1; i <= 10; i++)
            {
                do
                {
                    Console.Write($"Digite o {i}º valor positivo: ");
                    valor = Convert.ToDouble(Console.ReadLine());

                    if (valor <= 0)
                        Console.WriteLine("Erro! Digite apenas valores positivos.");

                } while (valor <= 0);

                if (i == 1 || valor > maior)
                    maior = valor;

                soma += valor;
            }

            Console.WriteLine("\nMaior valor: " + maior);
            Console.WriteLine("Soma dos valores: " + soma);
            Console.WriteLine("Média dos valores: " + (soma / 10));
        }
    }
}
