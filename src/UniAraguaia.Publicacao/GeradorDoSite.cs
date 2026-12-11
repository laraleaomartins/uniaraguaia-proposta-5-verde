using System.Security.Cryptography;
using UniAraguaia.Componentes.Paginas;

namespace UniAraguaia.Publicacao;

/// <summary>Gera o site estático completo numa pasta: a página, o visual, os scripts e as imagens.</summary>
public sealed class GeradorDoSite
{
    private readonly string _pastaDeSaida;

    public GeradorDoSite(string pastaDeSaida)
    {
        _pastaDeSaida = pastaDeSaida;
    }

    public async Task GerarAsync()
    {
        RecriarPastaDeSaida();
        await GerarPaginaInicialAsync();
        await GerarPaginasInternasAsync();
        CopiarArquivosEstaticos();
        CarimbarVersaoDoVisualEDosScripts();
        GerarArquivosDeHospedagem();
    }

    private void RecriarPastaDeSaida()
    {
        if (Directory.Exists(_pastaDeSaida))
        {
            Directory.Delete(_pastaDeSaida, recursive: true);
        }

        Directory.CreateDirectory(_pastaDeSaida);
    }

    private async Task GerarPaginaInicialAsync()
    {
        var pagina = MontagemDaPagina.CriarPaginaInicial();
        await using var renderizador = new RenderizadorDePaginas();
        var html = await renderizador.RenderizarAsync<PaginaInicial>(new Dictionary<string, object?> { ["Pagina"] = pagina });

        await File.WriteAllTextAsync(Path.Combine(_pastaDeSaida, "index.html"), html);
    }

    /// <summary>Cada página interna vira uma pasta com o próprio index.html (ex.: portal-uniaraguaia/quem-somos/index.html).</summary>
    private async Task GerarPaginasInternasAsync()
    {
        await using var renderizador = new RenderizadorDePaginas();

        foreach (var pagina in MontagemDaPagina.CriarPaginasInternas())
        {
            var html = await renderizador.RenderizarAsync<PaginaInterna>(new Dictionary<string, object?> { ["Pagina"] = pagina });
            var pasta = Path.Combine(_pastaDeSaida, pagina.Conteudo.Endereco);
            Directory.CreateDirectory(pasta);
            await File.WriteAllTextAsync(Path.Combine(pasta, "index.html"), html);
        }
    }

    private void CopiarArquivosEstaticos()
    {
        var origem = Path.Combine(AppContext.BaseDirectory, "wwwroot");

        foreach (var arquivo in Directory.EnumerateFiles(origem, "*", SearchOption.AllDirectories))
        {
            var destino = Path.Combine(_pastaDeSaida, Path.GetRelativePath(origem, arquivo));
            Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
            File.Copy(arquivo, destino, overwrite: true);
        }
    }

    /// <summary>
    /// Acrescenta "?v=" com uma marca do conteúdo ao endereço do site.css e do site.js em todas as páginas.
    /// Quando o arquivo muda, a marca muda e o navegador baixa a versão nova em vez de usar a guardada.
    /// </summary>
    private void CarimbarVersaoDoVisualEDosScripts()
    {
        var trocas = new Dictionary<string, string>
        {
            ["\"css/site.css\""] = $"\"css/site.css?v={MarcaDoArquivo("css", "site.css")}\"",
            ["\"js/site.js\""] = $"\"js/site.js?v={MarcaDoArquivo("js", "site.js")}\"",
        };

        foreach (var pagina in Directory.EnumerateFiles(_pastaDeSaida, "index.html", SearchOption.AllDirectories))
        {
            var html = File.ReadAllText(pagina);
            foreach (var (antes, depois) in trocas)
            {
                html = html.Replace(antes, depois);
            }

            File.WriteAllText(pagina, html);
        }
    }

    private string MarcaDoArquivo(string pasta, string arquivo)
    {
        var conteudo = File.ReadAllBytes(Path.Combine(_pastaDeSaida, pasta, arquivo));
        return Convert.ToHexString(SHA256.HashData(conteudo))[..10].ToLowerInvariant();
    }

    /// <summary>
    /// robots.txt pede aos buscadores que não indexem o protótipo;
    /// .nojekyll faz o GitHub Pages publicar os arquivos como estão.
    /// </summary>
    private void GerarArquivosDeHospedagem()
    {
        File.WriteAllText(Path.Combine(_pastaDeSaida, "robots.txt"), "User-agent: *\nDisallow: /\n");
        File.WriteAllText(Path.Combine(_pastaDeSaida, ".nojekyll"), "");
    }
}
