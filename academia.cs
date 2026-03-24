using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> nomes = new List<string>();
    static List<string> grupos = new List<string>();
    static List<double> cargas = new List<double>();
    static List<int> repeticoes = new List<int>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n========== MENU ===========");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");

            Console.Write("Escolha uma opção: ");
            int.TryParse(Console.ReadLine(), out opcao);

            Console.WriteLine("===========================");

            switch (opcao)
            {
                case 1:
                    AdicionarExercicio();
                    break;
                case 2:
                    ListarExercicios();
                    break;
                case 3:
                    BuscarExercicio();
                    break;
                case 4:
                    FiltrarGrupo();
                    break;
                case 5:
                    CalcularCargaTotal();
                    break;
                case 6:
                    ExercicioMaisPesado();
                    break;
                case 7:
                    RemoverExercicio();
                    break;
                case 0:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 0);
    }

    static void AdicionarExercicio()
    {
        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido!");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga;
        Console.Write("Carga (kg): ");
        if (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
        {
            Console.WriteLine("Carga inválida!");
            return;
        }

        int reps;
        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out reps) || reps < 1)
        {
            Console.WriteLine("Repetições inválidas!");
            return;
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

        Console.WriteLine("Exercício adicionado com sucesso!");
    }

    static void ListarExercicios()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} reps");
        }
    }

    static void BuscarExercicio()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome: ");
        string busca = Console.ReadLine();

        int index = nomes.FindIndex(n => n.ToLower() == busca.ToLower());

        if (index >= 0)
        {
            Console.WriteLine($"{nomes[index]} - {grupos[index]} - {cargas[index]}kg - {repeticoes[index]} reps");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static void FiltrarGrupo()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var resultado = nomes
            .Select((nome, i) => new { nome, grupo = grupos[i] })
            .Where(x => x.grupo.ToLower() == grupoBusca.ToLower())
            .ToList();

        if (resultado.Count == 0)
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        foreach (var item in resultado)
        {
            Console.WriteLine(item.nome);
        }
    }

    static void CalcularCargaTotal()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double total = cargas.Sum();
        Console.WriteLine($"Carga total do treino: {total} kg");
    }

    static void ExercicioMaisPesado()
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double maior = cargas.Max();
        int index = cargas.IndexOf(maior);

        Console.WriteLine($"Mais pesado: {nomes[index]} - {maior} kg");
    }

    static void RemoverExercicio()
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome do exercício: ");
        string nome = Console.ReadLine();

        int index = nomes.FindIndex(n => n.ToLower() == nome.ToLower());

        if (index >= 0)
        {
            nomes.RemoveAt(index);
            grupos.RemoveAt(index);
            cargas.RemoveAt(index);
            repeticoes.RemoveAt(index);

            Console.WriteLine("Exercício removido com sucesso!");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }
}
