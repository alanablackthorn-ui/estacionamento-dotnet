using System;

namespace Dioo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Estacionamento ===");

            Console.Write("Digite o preço inicial: ");
            decimal precoInicial = decimal.Parse(Console.ReadLine()!);

            Console.Write("Digite o preço por hora: ");
            decimal precoPorHora = decimal.Parse(Console.ReadLine()!);

            var estacionamento = new Estacionamento(precoInicial, precoPorHora);

            string opcao = string.Empty;

            while (opcao != "4")
            {
                Console.WriteLine();
                Console.WriteLine("Escolha uma opção:");
                Console.WriteLine("1 - Cadastrar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos");
                Console.WriteLine("4 - Encerrar");
                Console.Write("Opção: ");

                opcao = Console.ReadLine()!;

                switch (opcao)
                {
                    case "1":
                        estacionamento.AdicionarVeiculo();
                        break;

                    case "2":
                        estacionamento.RemoverVeiculo();
                        break;

                    case "3":
                        estacionamento.ListarVeiculos();
                        break;

                    case "4":
                        Console.WriteLine("Encerrando o sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida, tente novamente.");
                        break;
                }
            }
        }
    }
}

