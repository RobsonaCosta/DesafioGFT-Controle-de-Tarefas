using System;
using System.Collections.Generic; // Para usar List<T>

namespace ControleDeTarefas
{
    // Classe que representa uma tarefa
    class Tarefa
    {
        public string descricao;   // Texto da tarefa
        public bool concluida;     // Status: concluída ou não

        // Construtor: inicia a tarefa
        public Tarefa(string descricao)
        {
            this.descricao = descricao;
            this.concluida = false;
        }

        // Marca como concluída
        public void MarcarConcluida()
        {
            concluida = true;
        }

        // Altera a descrição da tarefa
        public void AlterarDescricao(string novaDescricao)
        {
            descricao = novaDescricao;
        }

        // Mostra a tarefa formatada com número
        public void Exibir(int numero)
        {
            string status = concluida ? "[X]" : "[ ]";
            Console.WriteLine(numero + " - " + status + " " + descricao);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Tarefa> listaTarefas = new List<Tarefa>(); // Lista de tarefas
            int opcao = 0; // Variável do menu

            do
            {
                // Menu principal
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1 - Adicionar tarefa");
                Console.WriteLine("2 - Listar tarefas");
                Console.WriteLine("3 - Marcar tarefa como concluída");
                Console.WriteLine("4 - Alterar descrição da tarefa");
                Console.WriteLine("5 - Sair");
                Console.Write("Escolha uma opção: ");
                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    // Adicionar nova tarefa
                    Console.Write("Digite a descrição da tarefa: ");
                    string desc = Console.ReadLine();
                    listaTarefas.Add(new Tarefa(desc));
                    Console.WriteLine("Tarefa adicionada!");
                }
                else if (opcao == 2)
                {
                    // Listar todas as tarefas
                    Console.WriteLine("\n--- Lista de Tarefas ---");
                    if (listaTarefas.Count == 0)
                        Console.WriteLine("Nenhuma tarefa cadastrada.");
                    else
                        for (int i = 0; i < listaTarefas.Count; i++)
                            listaTarefas[i].Exibir(i + 1);
                }
                else if (opcao == 3)
                {
                    // Marcar como concluída
                    Console.Write("Digite o número da tarefa: ");
                    int numero = int.Parse(Console.ReadLine());

                    if (numero > 0 && numero <= listaTarefas.Count)
                    {
                        listaTarefas[numero - 1].MarcarConcluida();
                        Console.WriteLine("Tarefa concluída!");
                    }
                    else
                        Console.WriteLine("Número inválido!");
                }
                else if (opcao == 4)
                {
                    // Alterar descrição da tarefa
                    Console.Write("Digite o número da tarefa: ");
                    int numero = int.Parse(Console.ReadLine());

                    if (numero > 0 && numero <= listaTarefas.Count)
                    {
                        Console.Write("Digite a nova descrição: ");
                        string novaDesc = Console.ReadLine();
                        listaTarefas[numero - 1].AlterarDescricao(novaDesc);
                        Console.WriteLine("Tarefa alterada!");
                    }
                    else
                        Console.WriteLine("Número inválido!");
                }

            } while (opcao != 5); // Sai quando opção for 5

            Console.WriteLine("Programa encerrado.");
        }
    }
}