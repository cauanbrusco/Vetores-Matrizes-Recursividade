using System;

public static class Menu
{
    public static void Exibir()
    {
        int opcao;

        do
        {
            Console.Clear();

            Console.WriteLine("==============================================");
            Console.WriteLine(" VETORES + MATRIZES + RECURSIVIDADE");
            Console.WriteLine("==============================================");
            Console.WriteLine("1  - Cadastro de Alunos");
            Console.WriteLine("2  - Média da Turma");
            Console.WriteLine("3  - Tabela de Valores");
            Console.WriteLine("4  - Soma dos Valores");
            Console.WriteLine("5  - Maior Valor");
            Console.WriteLine("6  - Boletim da Turma");
            Console.WriteLine("7  - Controle de Presença");
            Console.WriteLine("8  - Somatório Recursivo");
            Console.WriteLine("9  - Contagem Regressiva");
            Console.WriteLine("10 - Sequência de Fibonacci");
            Console.WriteLine("0  - Sair");
            Console.WriteLine("==============================================");

            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("\nOpção inválida!");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    activities.Questao1();
                    break;

                case 2:
                    activities.Questao2();
                    break;

                case 3:
                    activities.Questao3();
                    break;

                case 4:
                    activities.Questao4();
                    break;

                case 5:
                    activities.Questao5();
                    break;

                case 6:
                    activities.Questao6();
                    break;

                case 7:
                    activities.Questao7();
                    break;

                case 8:
                    activities.Questao8();
                    break;

                case 9:
                    activities.Questao9();
                    break;

                case 10:
                    activities.Questao10();
                    break;

                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        } while (opcao != 0);
    }
}