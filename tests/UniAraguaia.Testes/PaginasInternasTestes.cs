using System.Text.RegularExpressions;
using UniAraguaia.Conteudo;
using UniAraguaia.Publicacao;
using UniAraguaia.Visao;

namespace UniAraguaia.Testes;

/// <summary>Confere as páginas internas: todo curso tem a sua, todas são geradas e nenhum link interno fica quebrado.</summary>
public class PaginasInternasTestes : IDisposable
{
    private const string EnderecoDoSiteOficial = "https://www.uniaraguaia.edu.br/";

    private readonly string _pasta = Path.Combine(Path.GetTempPath(), $"uniaraguaia-paginas-{Guid.NewGuid():N}");

    [Fact]
    public void Todo_curso_do_catalogo_tem_uma_pagina()
    {
        var leitor = LeitorDeJson.DaPastaDoPrograma();
        var paginas = new RepositorioDePaginas(leitor).ListarPaginas().Select(pagina => pagina.Endereco).ToHashSet();
        var catalogo = new CatalogoDeCursosViewModel(new RepositorioDeCursos(leitor));

        var semPagina = catalogo.Cursos.Where(item => !paginas.Contains(item.Curso.Pagina)).Select(item => item.Curso.Nome);

        Assert.Empty(semPagina);
    }

    [Fact]
    public async Task Cada_pagina_vira_uma_pasta_com_index_html()
    {
        await new GeradorDoSite(_pasta).GerarAsync();

        var faltando = new RepositorioDePaginas(LeitorDeJson.DaPastaDoPrograma()).ListarPaginas()
            .Where(pagina => !File.Exists(Path.Combine(_pasta, pagina.Endereco, "index.html")))
            .Select(pagina => pagina.Endereco);

        Assert.Empty(faltando);
    }

    [Fact]
    public async Task Nenhum_link_interno_fica_quebrado()
    {
        await new GeradorDoSite(_pasta).GerarAsync();

        var quebrados = Directory.EnumerateFiles(_pasta, "index.html", SearchOption.AllDirectories)
            .SelectMany(LinksInternosQuebrados)
            .Distinct()
            .ToList();

        Assert.Empty(quebrados);
    }

    [Fact]
    public async Task Formulario_envia_para_o_site_oficial()
    {
        await new GeradorDoSite(_pasta).GerarAsync();

        var destinos = Directory.EnumerateFiles(_pasta, "index.html", SearchOption.AllDirectories)
            .SelectMany(arquivo => Regex.Matches(File.ReadAllText(arquivo), "<form[^>]*action=\"([^\"]*)\"").Select(achado => achado.Groups[1].Value))
            .ToList();

        Assert.NotEmpty(destinos);
        Assert.All(destinos, destino => Assert.StartsWith(EnderecoDoSiteOficial, destino));
    }

    public void Dispose()
    {
        if (Directory.Exists(_pasta))
        {
            Directory.Delete(_pasta, recursive: true);
        }
    }

    /// <summary>Links e imagens do próprio site cujo arquivo não existe, resolvidos como o navegador faz (com o &lt;base&gt;).</summary>
    private IEnumerable<string> LinksInternosQuebrados(string arquivo)
    {
        var html = File.ReadAllText(arquivo);
        var pastaDaPagina = new Uri(new Uri("http://site/"), $"{Path.GetRelativePath(_pasta, Path.GetDirectoryName(arquivo)!).Replace('\\', '/')}/");
        var marcaBase = Regex.Match(html, "<base href=\"([^\"]*)\"");
        var raiz = pastaDaPagina;
        if (marcaBase.Success)
        {
            raiz = new Uri(pastaDaPagina, marcaBase.Groups[1].Value);
        }

        return Regex.Matches(html, "(?:href|src)=\"([^\"#:]+)(?:#[^\"]*)?\"")
            .Select(achado => Uri.UnescapeDataString(new Uri(raiz, achado.Groups[1].Value).AbsolutePath.TrimStart('/')))
            .Select(ArquivoDoEndereco)
            .Where(caminho => !File.Exists(Path.Combine(_pasta, caminho)));
    }

    /// <summary>Endereço de pasta ("quem-somos/") é servido pelo index.html dela.</summary>
    private static string ArquivoDoEndereco(string caminho)
    {
        if (caminho.Length == 0 || caminho.EndsWith('/'))
        {
            return $"{caminho}index.html";
        }

        return caminho;
    }
}
