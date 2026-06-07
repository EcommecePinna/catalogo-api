using Microsoft.AspNetCore.Mvc;
using CatalogoApi.Models;

namespace CatalogoApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutoController : ControllerBase
{
    private readonly ILogger<ProdutoController> _logger;

    public ProdutoController(ILogger<ProdutoController> logger)
    {
        _logger = logger;
    }

    private static readonly List<Produto> Produtos = new()
    {
        new Produto { Id = 1, Nome = "Notebook", Preco = 4500.00m },
        new Produto { Id = 2, Nome = "Mouse", Preco = 150.00m }
    };

    [HttpGet]
    public ActionResult<IEnumerable<Produto>> GetAll()
    {
        _logger.LogInformation("Listando todos os produtos. Total: {Total}", Produtos.Count);
        return Ok(Produtos);
    }

    [HttpGet("{id}")]
    public ActionResult<Produto> GetById(int id)
    {
        var produto = Produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            _logger.LogWarning("Produto com ID {ProdutoId} não encontrado.", id);
            return NotFound(new { mensagem = $"Produto com ID {id} não encontrado." });
        }

        _logger.LogInformation("Produto {ProdutoId} encontrado: {Nome}", produto.Id, produto.Nome);
        return Ok(produto);
    }

    [HttpPost]
    public ActionResult<Produto> Create([FromBody] Produto novoProduto)
    {
        if (string.IsNullOrEmpty(novoProduto.Nome) || novoProduto.Preco <= 0)
        {
            _logger.LogWarning("Tentativa de criar produto com dados inválidos: {Nome}, {Preco}", novoProduto.Nome, novoProduto.Preco);
            return BadRequest(new { mensagem = "Dados inválidos para o produto." });
        }

        novoProduto.Id = Produtos.Any() ? Produtos.Max(p => p.Id) + 1 : 1;
        Produtos.Add(novoProduto);

        _logger.LogInformation("Produto criado com ID {ProdutoId}: {Nome}", novoProduto.Id, novoProduto.Nome);
        return CreatedAtAction(nameof(GetById), new { id = novoProduto.Id }, novoProduto);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Produto produtoAtualizado)
    {
        var produtoExistente = Produtos.FirstOrDefault(p => p.Id == id);

        if (produtoExistente == null)
        {
            _logger.LogWarning("Tentativa de atualizar produto inexistente. ID {ProdutoId}", id);
            return NotFound(new { mensagem = "Produto não encontrado." });
        }

        produtoExistente.Nome = produtoAtualizado.Nome;
        produtoExistente.Preco = produtoAtualizado.Preco;

        _logger.LogInformation("Produto {ProdutoId} atualizado.", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var produto = Produtos.FirstOrDefault(p => p.Id == id);

        if (produto == null)
        {
            _logger.LogWarning("Tentativa de remover produto inexistente. ID {ProdutoId}", id);
            return NotFound(new { message = "Produto não encontrado." });
        }

        Produtos.Remove(produto);
        _logger.LogInformation("Produto {ProdutoId} removido.", id);
        return NoContent();
    }
}