namespace UniAraguaia.Dominio.Paginas;

/// <param name="Link">Para onde a imagem leva quando é tocada, se levar.</param>
public sealed record BlocoDeImagem(string Src, string Alt, string? Link = null) : BlocoDeConteudo;
