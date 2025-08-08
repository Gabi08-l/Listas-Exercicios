internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("************************************************   Atividade 1  ");

        List<string> tarefas = new List<string>();
        tarefas.Add("Lvara Louça");
        tarefas.Add("Lavar carro");
        tarefas.Add("Dormir");
        tarefas.Add("Jogar");
        tarefas.Add("Estudar");

        tarefas.Insert(2, "Comer");

        tarefas[4] = "Fzer almoço";

        bool achou = tarefas.Contains("Lavar carro");

        if (achou)
        {
            Console.WriteLine("Achei");
        }
        else
        {
            Console.WriteLine("Ta aqui não");
        }

        tarefas.Remove("Estudar");

        foreach (string tarefa in tarefas)
        {
            Console.WriteLine(tarefa);
        }


        Console.WriteLine("************************************************   Atividade2  ");

        Dictionary<string, string> pessoas = new Dictionary<string, string>();

        // Adicionando itens ao dicionário
        pessoas.Add("Pedro", "998887665");
        pessoas.Add("Anna", "0099887768");
        pessoas.Add("Bias", "88776655");
        pessoas.Add("Yas", "665544332");
        pessoas.Add("Lara", "554433221");


        Console.WriteLine("\nImprimindo os valores na tela com KeyValuePair()");
        foreach (KeyValuePair<string, string> item in pessoas)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Nome: {item.Key}, Numero: {item.Value}");
        }

        Console.WriteLine("\nAnna mudou o numero guys");
        pessoas["Anna"] = "8899776655";
        foreach (var item in pessoas)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }


        Console.WriteLine("\nPesquisando um item no dicionário por chave");
        string nome;

        bool nomeExiste = pessoas.TryGetValue("Anna", out nome);

        if (nomeExiste)
        {
            Console.WriteLine($"achou {nome}");
        }
        else
        {
            Console.WriteLine("n achei");
        }

        pessoas.Remove("Lara");
        foreach (var item in pessoas)
        {
            // Imprimir chave e valor do dicionário
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        Console.WriteLine("************************************************   Atividade 3  ");

        Queue<string> fila = new Queue<string>();
        fila.Enqueue("João");
        fila.Enqueue("Maria");
        fila.Enqueue("José");
        fila.Enqueue("BRUNO");
        fila.Enqueue("MICHEL");

        foreach (var item in fila) ;
        {
            Console.WriteLine(fila);
        }

        string primeiro = fila.Dequeue();



    }
}