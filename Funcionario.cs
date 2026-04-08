class Funcionario
{
    public string Nome { get; set; }
    public string Cargo { get; set; }

    public Funcionario(string nome, string cargo)
    {
        Nome = nome;
        Cargo = cargo;
    }

    public void Promover(string novoCargo)
    {
        if (Cargo != novoCargo)
        {
            Cargo = novoCargo;
            Console.WriteLine("\nVocê foi promovido para o cargo {0}", novoCargo);
        }
        else
        {
            Console.WriteLine("\nNão é possível promover para o mesmo cargo.");
        }

        Console.WriteLine("\nFuncionário: {0}", Nome);
        Console.WriteLine("Cargo atual: {0}", Cargo);
    }
}