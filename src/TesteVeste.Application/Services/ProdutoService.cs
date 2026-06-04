using System.Xml;
using TesteVeste.Application.DTOs;
using TesteVeste.Application.Interfaces;
using TesteVeste.Application.Notifications;
using TesteVeste.Domain.Entities;
using TesteVeste.Domain.Interfaces;
using TesteVeste.Domain.Shared;

namespace TesteVeste.Application.Services;

// =============================================================================
//  TODO — SUA TAREFA
// =============================================================================
//  Implemente todos os métodos desta classe seguindo as regras de negócio abaixo.
//  Consulte o CategoriaService.cs como referência de implementação.
//
//  REGRAS DE NEGÓCIO:
//  [1] Nome é obrigatório e deve ter no máximo 100 caracteres.
//  [2] Preço deve ser maior que zero.
//  [3] Não pode existir dois produtos com o mesmo nome (ignorar capitalização).
//  [4] Um produto INATIVO não pode ser editado (UpdateAsync deve falhar).
//  [5] O DeleteAsync é um "soft delete": apenas define Ativo = false.
//
//  DICA: Use _notifications.AddNotification("mensagem") para registrar erros
//  e retorne CommandResult<T>.Failure(_notifications.Notifications) em caso de falha.
// =============================================================================

public class ProdutoService : IProdutoService
{
    private readonly ICategoriaRepository _categoryRepository;
    private readonly IProdutoRepository _productRepository;
    private readonly INotificationService _notifications;

    

    public ProdutoService(IProdutoRepository productRepository, INotificationService notifications, ICategoriaRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
        _notifications = notifications;
    }

    public async Task<CommandResult<PagedResult<ProdutoDto>>> GetAllAsync(int pagina, int tamanhoPagina)
    {
        // TODO: Busque os produtos paginados no repositório e mapeie para ProdutoDto.
        var produtosPaginadosResult = await _productRepository.GetAllAsync(pagina, tamanhoPagina);

        //Propriedades de ProdutoDtoo: Id, Nome, Descricao, Preco, Estoque, Ativo, DataCadastro, CategoriaId, CategoriaNome
        var dtos = produtosPaginadosResult.Itens.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Estoque = p.Estoque,
            Ativo = p.Ativo,
            DataCadastro = p.DataCadastro,
            CategoriaId = p.CategoriaId,
            CategoriaNome = p.Categoria?.Nome
        });

        return CommandResult<PagedResult<ProdutoDto>>.Success(new PagedResult<ProdutoDto>
        {
            Pagina = produtosPaginadosResult.Pagina,
            TamanhoPagina = produtosPaginadosResult.TamanhoPagina,
            TotalItens = produtosPaginadosResult.TotalItens,
            Itens = dtos
        });
    }
    
    public async Task<CommandResult<PagedResult<ProdutoDto>>> GetAllActiveProductsAsync(int pagina, int tamanhoPagina)
    {
        var produtosPaginadosResult = await _productRepository.GetAllActiveProductsAsync(pagina, tamanhoPagina);

        var dtos = produtosPaginadosResult.Itens.Select(p => new ProdutoDto
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Preco = p.Preco,
            Estoque = p.Estoque,
            Ativo = p.Ativo,
            DataCadastro = p.DataCadastro,
            CategoriaId = p.CategoriaId,
            CategoriaNome = p.Categoria?.Nome
        });

        return CommandResult<PagedResult<ProdutoDto>>.Success(new PagedResult<ProdutoDto>
        {
            Pagina = produtosPaginadosResult.Pagina,
            TamanhoPagina = produtosPaginadosResult.TamanhoPagina,
            TotalItens = produtosPaginadosResult.TotalItens,
            Itens = dtos
        });
    }

    public async Task<CommandResult<ProdutoDto>> GetByIdAsync(int id)
    {
        // TODO: Busque o produto pelo Id.
        var produto = await _productRepository.GetByIdAsync(id);
        //       Se não existir, adicione uma notificação e retorne Failure.
        if (produto is null)
        {
            _notifications.AddNotification("Produto não encontrado.");
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }
        return CommandResult<ProdutoDto>.Success(new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Ativo = produto.Ativo,
            DataCadastro = produto.DataCadastro,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome
        });
    }

    public async Task<CommandResult<ProdutoDto>> CreateAsync(CreateProdutoDto dto)
    {
        // TODO: Valide os campos (regras 1 e 2), verifique duplicidade de nome (regra 3)
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            _notifications.AddNotification("Nome é obrigatório.");
        }

        if(dto.Nome.Length > 100)
        {
            _notifications.AddNotification("Nome deve ter no máximo 100 caracteres.");
        }

        if (await _productRepository.ExistsWithNameAsync(dto.Nome))
        {
            _notifications.AddNotification("Já existe um produto com este nome.");
        }

        if (dto.Preco <= 0)
        {
            _notifications.AddNotification("Preço deve ser maior que zero.");
        }

        if (dto.CategoriaId is int categoriaId)
        {
            if (await _categoryRepository.GetByIdAsync(categoriaId) is null)
            {
                _notifications.AddNotification("Categoria não encontrada.");
            }
        }

        if (_notifications.HasNotifications)
        {
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }
        
        // e persista o novo produto.
        var produto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque,
            Ativo = true, // Novo produto é ativo por padrão
            DataCadastro = DateTime.UtcNow,
            CategoriaId = dto.CategoriaId
        };

        await _productRepository.AddAsync(produto);
        await _productRepository.SaveChangesAsync();

        return CommandResult<ProdutoDto>.Success(new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Ativo = produto.Ativo,
            DataCadastro = produto.DataCadastro,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome
        });
    }

    public async Task<CommandResult<ProdutoDto>> UpdateAsync(int id, UpdateProdutoDto dto)
    {
        // TODO: Busque o produto, valide se está ativo (regra 4),
        var produto = await _productRepository.GetByIdAsync(id);

        if (produto is null)
        {
            _notifications.AddNotification("Produto não encontrado.");
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }

        if (!produto.Ativo)
        {
            _notifications.AddNotification("Não é possível atualizar um produto inativo.");
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }

        //       valide os campos (regras 1 e 2), verifique duplicidade (regra 3)
        if (string.IsNullOrWhiteSpace(dto.Nome))
        {
            _notifications.AddNotification("Nome é obrigatório.");
        }

        if (dto.Nome.Length > 100)
        {
            _notifications.AddNotification("Nome deve ter no máximo 100 caracteres.");
        }

        if (await _productRepository.ExistsWithNameAsync(dto.Nome, id))
        {
            _notifications.AddNotification("Já existe um produto com este nome.");
        }

        if (dto.Preco <= 0)
        {
            _notifications.AddNotification("Preço deve ser maior que zero.");
        }

        var categoria = await _categoryRepository.GetByIdAsync(dto.CategoriaId);
        if (categoria is null)
        {
            _notifications.AddNotification("Categoria não encontrada.");
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }
        if (_notifications.HasNotifications)
        {
            return CommandResult<ProdutoDto>.Failure(_notifications.Notifications);
        }

        produto.Nome = dto.Nome;
        produto.Descricao = dto.Descricao;
        produto.Preco = dto.Preco;
        produto.Estoque = dto.Estoque;
        produto.CategoriaId = dto.CategoriaId;
        
        //       e salve as alterações.
        _productRepository.Update(produto);
        await _productRepository.SaveChangesAsync();

        return CommandResult<ProdutoDto>.Success(new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Estoque = produto.Estoque,
            Ativo = produto.Ativo,
            DataCadastro = produto.DataCadastro,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome
        });
    }

    public async Task<CommandResult<bool>> DeleteAsync(int id)
    {
        // TODO: Busque o produto. Se não existir, retorne Failure.
        var produto = await _productRepository.GetByIdAsync(id);
        if (produto is null)        {
            _notifications.AddNotification("Produto não encontrado.");
            return CommandResult<bool>.Failure(_notifications.Notifications);
        }
        // Caso contrário, defina Ativo = false e salve (regra 5).
        produto.Ativo = false;
        _productRepository.Update(produto);
        await _productRepository.SaveChangesAsync();
        return CommandResult<bool>.Success(true);
    }
}