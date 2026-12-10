namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um slide do carrossel de notícias do topo.</summary>
/// <param name="UsaSeloMec">Mostra o selo "Conceito 5" no lugar do título.</param>
public sealed record Noticia(
    string Imagem,
    string TextoAlternativo,
    string Chapeu,
    string Titulo,
    string Resumo,
    Link Acao,
    bool UsaSeloMec);
