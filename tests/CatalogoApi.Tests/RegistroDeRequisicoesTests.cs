using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;

namespace CatalogoApi.Tests;

public class RegistroDeRequisicoesTests
{
    private const string Categoria = "HttpLoggingMiddleware";

    [Fact]
    public async Task Registra_o_corpo_recebido_e_o_devolvido()
    {
        var logs = new LogsEmMemoria();
        using var api = new Api(logs);

        var resposta = await api.CreateClient().PostAsJsonAsync("/produto", new { nome = "Teclado", preco = 100 });

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var registro = Assert.Single(await logs.EsperarAsync(Categoria));
        Assert.Contains("RequestBody: {\"nome\":\"Teclado\",\"preco\":100}", registro);
        Assert.Contains("ResponseBody: {\"id\":", registro);
    }

    [Fact]
    public async Task Nao_registra_query_string_nem_cabecalhos()
    {
        var logs = new LogsEmMemoria();
        using var api = new Api(logs);
        var cliente = api.CreateClient();
        cliente.DefaultRequestHeaders.Add("apikey", "valor-do-cabecalho");

        var resposta = await cliente.GetAsync("/produto?chave=valor-da-url");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var registro = Assert.Single(await logs.EsperarAsync(Categoria));
        Assert.DoesNotContain("valor-do-cabecalho", registro);
        Assert.DoesNotContain("valor-da-url", registro);
    }

    [Fact]
    public async Task Nao_registra_a_verificacao_de_saude()
    {
        var logs = new LogsEmMemoria();
        using var api = new Api(logs);
        var cliente = api.CreateClient();

        var saude = await cliente.GetAsync("/health");
        await cliente.GetAsync("/produto/1");

        Assert.Equal(HttpStatusCode.OK, saude.StatusCode);
        var registro = Assert.Single(await logs.EsperarAsync(Categoria));
        Assert.Contains("Path: /produto/1", registro);
    }

    // Sobe a API em memória, com os logs guardados em uma lista
    private sealed class Api(LogsEmMemoria logs) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");
            builder.ConfigureLogging(logging => logging.AddProvider(logs));
        }
    }

    private sealed class LogsEmMemoria : ILoggerProvider
    {
        private readonly ConcurrentQueue<(string Categoria, string Mensagem)> _linhas = new();

        public ILogger CreateLogger(string categoryName) => new Registrador(categoryName, _linhas);

        public void Dispose()
        {
            // Nada a liberar: os logs ficam só em memória
        }

        // O registro é gravado logo depois da resposta, então espera até ele aparecer
        public async Task<List<string>> EsperarAsync(string categoria)
        {
            for (var tentativa = 0; tentativa < 50; tentativa++)
            {
                var encontrados = _linhas.Where(l => l.Categoria.EndsWith(categoria)).Select(l => l.Mensagem).ToList();
                if (encontrados.Count > 0)
                {
                    return encontrados;
                }

                await Task.Delay(100);
            }

            return [];
        }

        private sealed class Registrador(string categoria, ConcurrentQueue<(string, string)> linhas) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter) => linhas.Enqueue((categoria, formatter(state, exception)));
        }
    }
}
