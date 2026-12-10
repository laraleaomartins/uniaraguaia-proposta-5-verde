namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um slide do carrossel de notícias do topo.</summary>
/// <param name="UsaSeloMec">Mostra o selo "Conceito 5" no lugar do título.</param>
/// <param name="Exemplo">Notícia montada só para mostrar o carrossel; ganha a etiqueta "Exemplo de notícia".</param>
/// <param name="NumeroEmDestaque">Número grande desenhado no fundo do slide (ex.: "2027"). Deixa o slide no formato de destaque.</param>
/// <param name="Etiquetas">Pequenas etiquetas mostradas abaixo do texto (ex.: as formas de ingresso).</param>
public sealed record Noticia(
    string Imagem,
    string TextoAlternativo,
    string Chapeu,
    string Titulo,
    string Resumo,
    Link Acao,
    bool UsaSeloMec,
    bool Exemplo = true,
    string? NumeroEmDestaque = null,
    IReadOnlyList<string>? Etiquetas = null)
{
    public bool EhDestaque => NumeroEmDestaque is not null;
}
