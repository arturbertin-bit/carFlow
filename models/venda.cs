namespace carFlow.models;
public class Venda
{
    public Cliente Cliente { get; set; } // Add conexão aqui tambem
    public Carro Carro { get; set; } // Adicionar conexão com a classe carro
    public double Valor { get; set; }
    public DateTime Data { get; set; }

    public Venda (Cliente cliente, Carro carro, double valor, DateTime data)
    {
        Cliente = cliente;
        Carro = carro;
        Valor = valor;
        Data = data;
    }
}