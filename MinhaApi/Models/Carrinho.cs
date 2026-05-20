namespace MinhaApi.Models;

public class Carrinho
{
    public int ?Id { get; set; }
    public int ?UserId { get; set; }
    public List<Produto>? Produtos { get; set; }
}