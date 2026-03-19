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

        while(opcao != 0)
        {

            Console.WriteLine("1 - Adicionar exercicio");
            Console.WriteLine("2 - Listar exercicios");
            Console.WriteLine("3 - Buscar exercicio por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercicio mais pesado");
            Console.WriteLine("7 - Remover exercicio");
            Console.WriteLine("0 - Sair");
            Console.Write("Opcao: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch(opcao)
            {
                case 1:
                adicionar();
                break;

                case 2:
                listar();
                break;

                case 3:
                buscar();
                break;

                case 4:
                filtrar();
                break;

                case 5:
                total();
                break;

                case 6:
                maisPesado();
                break;

                case 7:
                remover();
                break;
            }

            Console.WriteLine();
        }

    }



    static void adicionar()
    {

        string nome = "";

        while(nome == "")
        {
            Console.Write("Nome do exercicio: ");
            nome = Console.ReadLine();
        }

        string grupo = "";

        while(grupo == "")
        {
            Console.Write("Grupo muscular: ");
            grupo = Console.ReadLine();
        }

        double carga = -1;

        while(carga < 0)
        {
            Console.Write("Carga (kg): ");
            double.TryParse(Console.ReadLine(), out carga);
        }

        int reps = 0;

        while(reps < 1)
        {
            Console.Write("Repeticoes: ");
            int.TryParse(Console.ReadLine(), out reps);
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(reps);

    }



    static void listar()
    {

        if(nomes.Count == 0)
        {
            Console.WriteLine("Lista vazia");
        }
        else
        {
            for(int i = 0; i < nomes.Count; i++)
            {
                Console.WriteLine(nomes[i] + " - " + grupos[i] + " - " + cargas[i] + "kg - " + repeticoes[i]);
            }
        }

    }



    static void buscar()
    {

        Console.Write("Buscar nome: ");
        string busca = Console.ReadLine();

        var res = nomes
            .Select((n, i) => new { n, i })
            .Where(x => x.n.ToLower() == busca.ToLower())
            .FirstOrDefault();

        if(res == null)
        {
            Console.WriteLine("Exercicio nao encontrado");
        }
        else
        {
            int i = res.i;
            Console.WriteLine(nomes[i] + " - " + grupos[i] + " - " + cargas[i] + "kg - " + repeticoes[i]);
        }

    }



    static void filtrar()
    {

        Console.Write("Grupo: ");
        string g = Console.ReadLine();

        var lista = nomes
            .Select((n, i) => new { n, i })
            .Where(x => grupos[x.i].ToLower() == g.ToLower())
            .ToList();

        if(lista.Count == 0)
        {
            Console.WriteLine("Nenhum encontrado");
        }
        else
        {
            foreach(var item in lista)
            {
                Console.WriteLine(item.n);
            }
        }

    }



    static void total()
    {

        if(cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia");
        }
        else
        {
            double soma = cargas.Sum();
            Console.WriteLine("Carga total: " + soma);
        }

    }



    static void maisPesado()
    {

        if(cargas.Count == 0)
        {
            Console.WriteLine("Lista vazia");
        }
        else
        {
            double max = cargas.Max();
            int idx = cargas.IndexOf(max);

            Console.WriteLine(nomes[idx] + " - " + max + "kg");
        }

    }



    static void remover()
    {

        Console.Write("Nome para remover: ");
        string rem = Console.ReadLine();

        int index = nomes.FindIndex(x => x.ToLower() == rem.ToLower());

        if(index == -1)
        {
            Console.WriteLine("Exercicio nao encontrado");
        }
        else
        {
            nomes.RemoveAt(index);
            grupos.RemoveAt(index);
            cargas.RemoveAt(index);
            repeticoes.RemoveAt(index);

            Console.WriteLine("Removido");
        }

    }

}