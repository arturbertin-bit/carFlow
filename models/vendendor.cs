namespace carFlow.models;

public class Vendedor
{
    public string Nome { get; set; }
    public string Sobrenome { get; set; }

    public Vendedor (string nome, string sobrenome)
    {
        Nome = nome;
        Sobrenome = sobrenome;
    }
}