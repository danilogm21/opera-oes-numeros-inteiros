using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Rsoma, num1Soma = 0, num2Soma = 0,
             Rmultiplicacao = 0, num1Multi = 0, num2Multi = 0,
             Rsubtracao = 0, num1Sub = 0, num2Sub = 0, opcao = 0;         

            double Rdivisao = 0, num1Div = 0, num2Div = 0;

            {

                Console.Write("Escolha uma opção: ");
                Console.Write("\n\n1-Soma\n2-Subtração\n3-Multiplicação\n4-Divisão\nEscolha: ");
                opcao = int.Parse(Console.ReadLine());               

                    if (opcao == 1)
                    {
                        Console.Write("\nDigite dois números inteiros para que a soma seja realizada: ");
                        Console.Write("\nNúmero 1: ");
                        num1Soma = int.Parse(Console.ReadLine());
                        Console.Write("Número 2: ");
                        num2Soma = int.Parse(Console.ReadLine());
                        Rsoma = num1Soma + num2Soma;
                        Console.Write("\nO resultado é: " + Rsoma);

                    }                    
                  
                    if (opcao == 2)
                    {
                       Console.Write("Digite dois números inteiros para que a subtração seja realizada: ");
                       Console.Write("\nNúmero 1: ");
                       num1Sub = int.Parse(Console.ReadLine());
                       Console.Write("Número 2: ");
                       num2Sub = int.Parse(Console.ReadLine());
                       Rsubtracao = num1Sub - num2Sub;
                       Console.Write("\nO resultado é: " + Rsubtracao);
                    }   
                    
                    if (opcao == 3)
                    {
                        Console.Write("Digite dois números inteiros para que a multiplicação seja realizada: ");
                        Console.Write("\nNúmero 1: ");
                        num1Multi = int.Parse(Console.ReadLine());
                        Console.Write("Número 2: ");
                        num2Multi = int.Parse(Console.ReadLine());
                        Rmultiplicacao = num1Multi * num2Multi;
                        Console.Write("\nO resultado é: " + Rmultiplicacao);
                    }

                    if (opcao == 4)
                    {
                        Console.Write("Digite dois números inteiros para que a divisão seja realizada: ");
                        Console.Write("\nNúmero 1: ");
                        num1Div = int.Parse(Console.ReadLine());
                        Console.Write("Número 2: ");
                        num2Div = int.Parse(Console.ReadLine());
                        Rdivisao = num1Div / num2Div;
                        Console.Write("\nO resultado é: " + Rdivisao);
                    }
                }

                Console.ReadKey();                
            }
        }
    }
