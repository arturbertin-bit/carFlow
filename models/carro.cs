namespace carFlow.models;

public class Carro
{
    public string Nome { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Ano { get; set; }
    public double Preco { get; set; }
    public string Cor { get; set; }

    public Carro (string nome, string marca, string modelo, int ano, double preco, string cor) {
        Nome = nome;
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
        Preco = preco;
        Cor = cor;
    }
}