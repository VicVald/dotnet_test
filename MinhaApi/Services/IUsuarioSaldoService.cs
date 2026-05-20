using MinhaApi.DTOs.Carrinho;

namespace MinhaApi.Services;

public interface IUsuarioSaldoService
{
    Task<CarrinhoResponseDto> DebitarSaldoCarrinhoAsync(int usuarioId, int carrinhoId);
    Task<CarrinhoResponseDto> DebitarSaldoAsync(int usuarioId, int produtoId, decimal valor);
    Task<decimal> GetSaldoAsync(int usuarioId);
    Task<bool> AumentarSaldoAsync(int usuarioId, decimal valor);
}
