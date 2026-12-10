using System.Text.RegularExpressions;
using UniAraguaia.Publicacao;

namespace UniAraguaia.Testes;

/// <summary>Gera o site numa pasta temporária e confere o que precisa sair dele.</summary>
public class GeradorDoSiteTestes : IDisposable
{
    private readonly string _pasta = Path.Combine(Path.GetTempPath(), "uniaraguaia-teste-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task Gera_a_pagina_com_os_arquivos_de_visual_e_hospedagem()
    {
        await new GeradorDoSite(_pasta).GerarAsync();

        Assert.True(File.Exists(Path.Combine(_pasta, "index.html")));
        Assert.True(File.Exists(Path.Combine(_pasta, "css", "site.css")));
        Assert.True(File.Exists(Path.Combine(_pasta, "js", "site.js")));
        Assert.True(File.Exists(Path.Combine(_pasta, ".nojekyll")));
        Assert.Contains("Disallow: /", await File.ReadAllTextAsync(Path.Combine(_pasta, "robots.txt")));
    }

    [Fact]
    public async Task A_pagina_pede_para_nao_ser_indexada_e_mostra_a_bandeira_da_UniAraguaia_USA()
    {
        var html = await GerarPaginaAsync();

        Assert.Contains("noindex", html);
        Assert.Contains("img/bandeira-estados-unidos.png", html);
    }

    [Fact]
    public async Task Toda_imagem_usada_na_pagina_existe()
    {
        var html = await GerarPaginaAsync();

        var faltando = Regex.Matches(html, "src=\"(img/[^\"]+)\"")
            .Select(achado => achado.Groups[1].Value)
            .Distinct()
            .Where(caminho => !File.Exists(Path.Combine(_pasta, caminho)));

        Assert.Empty(faltando);
    }

    public void Dispose()
    {
        if (Directory.Exists(_pasta))
        {
            Directory.Delete(_pasta, recursive: true);
        }
    }

    private async Task<string> GerarPaginaAsync()
    {
        await new GeradorDoSite(_pasta).GerarAsync();

        return await File.ReadAllTextAsync(Path.Combine(_pasta, "index.html"));
    }
}
