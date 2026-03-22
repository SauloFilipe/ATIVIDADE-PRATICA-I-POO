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
        int opcao = -1;
        while (opcao != 0)
        {
            Console.Clear();
            Console.WriteLine("--- SISTEMA DE TREINO ACADEMIA ---");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Busca de exercício por nome");
            Console.WriteLine("4 - Filtro por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");
            Console.Write("\nEscolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao)) opcao = -1;

            switch (opcao)
            {
                case 1: AdicionarExercicio(); break;
                case 2: ListarExercicios(); break;
                case 3: BuscarNome(); break;
                case 4: FiltrarGrupo(); break;
                case 5: CalcularCargaTotal(); break;
                case 6: ExibirMaisPesado(); break;
                case 7: RemoverExercicio(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }
            if (opcao != 0) { Console.WriteLine("\nPressione qualquer tecla para continuar..."); Console.ReadKey(); }

        } while (opcao != 0);
    }

    static void AdicionarExercicio()
    {
        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(nome)) { 
            Console.Write("Nome inválido! Digite novamente: ");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga;
        Console.Write("Carga (kg): ");
        while (!double.TryParse(Console.ReadLine(), out carga) || carga < 0) { 
            Console.Write("Carga inválida (>=0)! Tente de novo: "); 
        }

        int reps;
        Console.Write("Repetições: ");
        while (!int.TryParse(Console.ReadLine(), out reps) || reps < 1) { 
            Console.Write("Repetições inválidas (>=1)! Tente de novo: "); 
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);
        Console.WriteLine("Exercício adicionado com sucesso!");
    }

    static void ListarExercicios()
    {
        if (nomes.Count == 0) { 
            Console.WriteLine("Nenhum exercício cadastrado."); 
            return; 
        }

        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]}kg - {repeticoes[i]} reps");
        }
    }

    static void BuscarNome()
    {
        Console.Write("Digite o nome do exercício: ");
        string busca = Console.ReadLine();

        var index = nomes.FindIndex(n => n.Equals(busca, StringComparison.OrdinalIgnoreCase));

        if (index != -1)
            Console.WriteLine($"Encontrado: {nomes[index]} | Grupo: {grupos[index]} | Carga: {cargas[index]}kg");
        else
            Console.WriteLine("Exercício não encontrado.");
    }

    static void FiltrarGrupo()
    {
        Console.Write("Grupo muscular para filtro: ");
        string grupoBusca = Console.ReadLine();

        var encontrados = nomes.Where((n, i) => grupos[i].Equals(grupoBusca, StringComparison.OrdinalIgnoreCase)).ToList();

        if (encontrados.Any())
            encontrados.ForEach(n => Console.WriteLine($"- {n}"));
        else
            Console.WriteLine("Nenhum exercício encontrado para este grupo.");
    }

    static void CalcularCargaTotal()
    {
        double total = cargas.Sum();
        Console.WriteLine($"A carga total do treino é: {total} kg");
    }

    static void ExibirMaisPesado()
    {
        if (!cargas.Any()) { Console.WriteLine("Lista vazia."); return; }

        double maiorCarga = cargas.Max();
        int index = cargas.IndexOf(maiorCarga);

        Console.WriteLine($"Mais pesado: {nomes[index]} com {cargas[index]}kg");
    }

    static void RemoverExercicio()
    {
        Console.Write("Nome do exercício para remover: ");
        string nomeRemover = Console.ReadLine();
        int index = nomes.FindIndex(n => n.Equals(nomeRemover, StringComparison.OrdinalIgnoreCase));

        if (index != -1)
        {
            nomes.RemoveAt(index);
            grupos.RemoveAt(index);
            cargas.RemoveAt(index);
            repeticoes.RemoveAt(index);
            Console.WriteLine("Exercício removido de todas as listas.");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }
}