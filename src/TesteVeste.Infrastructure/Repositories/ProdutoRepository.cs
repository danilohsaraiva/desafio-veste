using Microsoft.EntityFrameworkCore;
using TesteVeste.Domain.Entities;
using TesteVeste.Domain.Interfaces;
using TesteVeste.Domain.Shared;
using TesteVeste.Infrastructure.Data;

namespace TesteVeste.Infrastructure.Repositories;

// =============================================================================
//  TODO — SUA TAREFA
// =============================================================================
//  Implemente todos os métodos deste repositório usando Entity Framework Core.
//  Consulte o CategoriaRepository.cs como referência de implementação.
//
//  DICAS:
//  - Use _context.Produtos para acessar a tabela de produtos.
//  - Use .Include(p => p.Categoria) para carregar a categoria junto com o produto.
//  - Use .AsNoTracking() em consultas de leitura.
//  - Use Skip/Take para paginação: Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina)
//  - Para ExistsWithNameAsync, compare nomes ignorando maiúsculas/minúsculas.
// =============================================================================

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Produto>> GetAllAsync(int pagina, int tamanhoPagina)
    {
        // TODO: Retorne os produtos paginados incluindo a Categoria.
        var query = _context.Produtos
            .Include(p => p.Categoria)
            .AsNoTracking();

        var totalItens = query.Count();

        // Construa um PagedResult<Produto> com Pagina, TamanhoPagina, TotalItens e Itens.
        var itens = await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return new PagedResult<Produto>
        {
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = totalItens,
            Itens = itens
        };
    }

    public async Task<PagedResult<Produto>> GetAllActiveProductsAsync(int pagina, int tamanhoPagina)
    {
        var query = _context.Produtos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .Where(p => p.Ativo);

        var totalItens = query.Count();

        var itens = await query
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return new PagedResult<Produto>
        {
            Pagina = pagina,
            TamanhoPagina = tamanhoPagina,
            TotalItens = totalItens,
            Itens = itens
        };
    }

    public async Task<Produto?> GetByIdAsync(int id)
    {
        // TODO: Retorne o produto pelo Id incluindo a Categoria.
        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        // Retorne null se não encontrado.

        return produto;
    }

    public async Task<bool> ExistsWithNameAsync(string nome, int? excludeId = null)
    {
        // TODO: Retorne true se já existir um produto com o mesmo nome.
        var exists = await _context.Produtos
            .AsNoTracking()
            .AnyAsync(p => p.Nome.ToLower() == nome.ToLower() && (!excludeId.HasValue || p.Id != excludeId.Value));

        // Ignore o produto com Id == excludeId (usado ao atualizar).
        return exists;
    }

    public Task AddAsync(Produto produto)
    {
        // TODO: Adicione o produto ao contexto (sem salvar ainda).
        _context.Produtos.Add(produto);
        return Task.CompletedTask;
    }

    public void Update(Produto produto)
    {
        // TODO: Marque o produto como modificado no contexto (sem salvar ainda).
        _context.Produtos.Update(produto);

    }

        public async Task SoftDeleteAsync(int id)
        {
        var produto = _context.Produtos.Find(id);
            
            if (produto != null)        {
                produto.Ativo = false;
                _context.Produtos.Update(produto);
                await _context.SaveChangesAsync();
            }
        }

    public async Task<bool> SaveChangesAsync()
    {
        // TODO: Salve as alterações e retorne true se ao menos uma linha foi afetada.
        var result = await _context.SaveChangesAsync();
        
        return result > 0;
    }
}
