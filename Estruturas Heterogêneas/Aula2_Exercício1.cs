// Faça um programa com um menu de opções que possa cadastrar o nome, o preço unitário, a quantidade em estoque e a data de validade (mês e ano) de 30 produtos. Depois dos dados serem informados, o programa deve conter uma opção que, por meio de uma função, possa listar os produtos acima de um determinado valor fornecido pelo usuário. 
// ============================================================================================

using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCompiler
{
    struct Produto
    {
        public string Nome;
        public double PrecoUni;
        public int QtdeEstoque;
        public Data Validade;
    }
    struct Data
    {
        public string Mês;
        public string Ano;
    }
    class Program
    {
        public static void Main(string[] args)
        {
            Produto[] CadProd = new Produto[5];
            int Op;
            do
            {
                Console.Clear();
                Console.WriteLine("Opções:\n");
                Console.WriteLine("1 - Cadastrar Novo Produto");
                Console.WriteLine("2 - Listar Produtos em Estoque");
                Console.WriteLine("3 - Sair");
                Console.WriteLine("\nDigite a Opção:");

                Op = int.Parse(Console.ReadLine);

                switch (Op)
                {
                    case 1:
                        Cadastrar(CadProd);
                        break;
                    case 2:
                        Listar(CadProd);
                        break;
                    case 3:
                        Console.WriteLine("Saída do Programa!");
                        Thread.Sleep(2000);
                        break;
                    default:
                        Console.WriteLine("\nOpção Inválida!");
                        Thread.Sleep(2000);
                        break;
                }
            } while (Op != 3);
        }
        static void Cadastrar(Produto[] P)
        {
            Console.Clear();
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"\nNome do Produto{i + 1}: ");
                P[i].Nome = Console.ReadLine();

                Console.Write("Preço Unitário: ");
                P[i].PrecoUni = Console.ReadLine();

                Console.Write("Quantidade em Estoque: ");
                P[i].QtdeEstoque = Console.ReadLine();

                Console.Write("Mês de Validade: ");
                P[i].Validade.Mês = Console.ReadLine();

                Console.Write("Ano de Validade: ");
                P[i].Validade.Ano = Console.ReadLine();
            }
        }

        static void Listar(Produto[] P)
        {
            double Preço;
            Console.Clear();

            Console.Write("Digite o preço do produto (Filtro): ");
            Preço = double.Parse(Console.ReadLine);

            for (int i = 0; i < 5; i++)
            {
                if (P[i].PrecoUni >= Preço)
                {
                    Console.WriteLine($"\n{P[i].Nome}");
                    Console.WriteLine($"Preço Unitário (R$) {P[i].PrecoUni:F2}");
                    Console.WriteLine($"Quantidade em Estoque: {P[i].QtdeEstoque}");
                    Console.WriteLine($"Vencimento: {P[i].Validade.Mês}/{P[i].Validade.Ano}");                
                }   
            }
        }
    }
}