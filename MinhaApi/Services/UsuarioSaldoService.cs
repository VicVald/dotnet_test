using MinhaApi.Data;
using MinhaApi.DTOs.Carrinho;
using MinhaApi.DTOs.Produto;
using MinhaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MinhaApi.Services;

public class UsuarioSaldoService : IUsuarioSaldoService
{
    private readonly AppDbContext _context;

    public UsuarioSaldoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CarrinhoResponseDto> DebitarSaldoCarrinhoAsync(int usuarioId, int carrinhoId)
    {
        var usuario = await _context.Users.FindAsync(usuarioId);
        var carrinho = await _context.Carrinhos
            .Include(c => c.Produtos)
            .FirstOrDefaultAsync(c => c.Id == carrinhoId && c.UserId == usuarioId);

        var response = new CarrinhoResponseDto
        {
            UserId = usuarioId,
            CarrinhoId = carrinhoId,
            ProdutosComprados = new List<ProdutoCarrinhoDto>(),
            DataCompra = DateTime.UtcNow
        };

        if (usuario == null)
        {
            response.SucessoCompra = false;
            response.Mensagem = "Usuário não encontrado";
            return response;
        }

        if (carrinho == null || carrinho.Produtos == null || carrinho.Produtos.Count == 0)
        {
            response.SucessoCompra = false;
            response.Mensagem = "Carrinho vazio ou não encontrado";
            return response;
        }

        decimal valorTotal = carrinho.Produtos.Sum(p => p.Price ?? 0);
        response.SaldoAnterior = usuario.Saldo ?? 0;

        if ((usuario.Saldo ?? 0) < valorTotal)
        {
            response.SucessoCompra = false;
            response.Mensagem = $"Saldo insuficiente. Saldo atual: {usuario.Saldo}, Valor total: {valorTotal}";
            response.SaldoAtual = usuario.Saldo ?? 0;
            response.ValorTotal = valorTotal;
            return response;
        }

        usuario.Saldo -= valorTotal;
        response.ProdutosComprados = carrinho.Produtos.Select(p => new ProdutoCarrinhoDto
        {
            ProdutoId = p.Id ?? 0,
            ProdutoName = p.Name,
            Preco = p.Price ?? 0
        }).ToList();

        await _context.SaveChangesAsync();

        response.SucessoCompra = true;
        response.SaldoAtual = usuario.Saldo ?? 0;
        response.ValorTotal = valorTotal;
        response.Mensagem = "Compra realizada com sucesso";

        return response;
    }

    public async Task<CarrinhoResponseDto> DebitarSaldoAsync(int usuarioId, int produtoId, decimal valor)
    {
        var usuario = await _context.Users.FindAsync(usuarioId);
        var produto = await _context.Produtos.FindAsync(produtoId);

        var response = new CarrinhoResponseDto
        {
            UserId = usuarioId,
            ProdutosComprados = new List<ProdutoCarrinhoDto>(),
            DataCompra = DateTime.UtcNow
        };

        if (usuario == null)
        {
            response.SucessoCompra = false;
            response.Mensagem = "Usuário não encontrado";
            return response;
        }

        if (produto == null)
        {
            response.SucessoCompra = false;
            response.Mensagem = "Produto não encontrado";
            return response;
        }

        response.SaldoAnterior = usuario.Saldo ?? 0;

        if ((usuario.Saldo ?? 0) < valor)
        {
            response.SucessoCompra = false;
            response.Mensagem = $"Saldo insuficiente. Saldo atual: {usuario.Saldo}";
            response.SaldoAtual = usuario.Saldo ?? 0;
            response.ValorTotal = valor;
            return response;
        }

        usuario.Saldo -= valor;
        response.ProdutosComprados.Add(new ProdutoCarrinhoDto
        {
            ProdutoId = produto.Id ?? 0,
            ProdutoName = produto.Name,
            Preco = valor
        });

        await _context.SaveChangesAsync();

        response.SucessoCompra = true;
        response.SaldoAtual = usuario.Saldo ?? 0;
        response.ValorTotal = valor;
        response.Mensagem = "Compra realizada com sucesso";

        return response;
    }

    public async Task<decimal> GetSaldoAsync(int usuarioId)
    {
        var usuario = await _context.Users.FindAsync(usuarioId);
        return usuario?.Saldo ?? 0;
    }

    public async Task<bool> AumentarSaldoAsync(int usuarioId, decimal valor)
    {
        var usuario = await _context.Users.FindAsync(usuarioId);
        
        if (usuario == null)
            return false;

        usuario.Saldo = (usuario.Saldo ?? 0) + valor;
        await _context.SaveChangesAsync();
        
        return true;
    }
}
