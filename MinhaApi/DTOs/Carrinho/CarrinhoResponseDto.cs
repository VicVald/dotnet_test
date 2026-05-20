using MinhaApi.DTOs.Produto;

namespace MinhaApi.DTOs.Carrinho;

public class CarrinhoResponseDto
{
    public int UserId { get; set; }
    public int CarrinhoId { get; set; }
    public List<ProdutoCarrinhoDto>? ProdutosComprados { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal SaldoAnterior { get; set; }
    public decimal SaldoAtual { get; set; }
    public bool SucessoCompra { get; set; }
    public string ?Mensagem { get; set; }
    public DateTime DataCompra { get; set; }
}
