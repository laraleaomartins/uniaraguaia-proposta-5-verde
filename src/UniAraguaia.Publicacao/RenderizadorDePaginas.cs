using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace UniAraguaia.Publicacao;

/// <summary>Transforma um componente Razor em HTML pronto, sem precisar de servidor.</summary>
public sealed class RenderizadorDePaginas : IAsyncDisposable
{
    private readonly ServiceProvider _servicos;
    private readonly HtmlRenderer _renderizador;

    public RenderizadorDePaginas()
    {
        _servicos = new ServiceCollection().AddLogging().BuildServiceProvider();
        _renderizador = new HtmlRenderer(_servicos, _servicos.GetRequiredService<ILoggerFactory>());
    }

    public Task<string> RenderizarAsync<TComponente>(IDictionary<string, object?> parametros)
        where TComponente : IComponent
    {
        return _renderizador.Dispatcher.InvokeAsync(async () =>
        {
            var resultado = await _renderizador.RenderComponentAsync<TComponente>(ParameterView.FromDictionary(parametros));
            return resultado.ToHtmlString();
        });
    }

    public async ValueTask DisposeAsync()
    {
        await _renderizador.DisposeAsync();
        await _servicos.DisposeAsync();
    }
}
