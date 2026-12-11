namespace UniAraguaia.Dominio.Paginas;

/// <param name="Link">Para onde a imagem leva quando é tocada, se levar.</param>
/// <param name="Larga">Se a imagem sai da coluna do texto e ocupa até 1200 px (para faixas largas).</param>
public sealed record BlocoDeImagem(string Src, string Alt, string? Link = null, bool Larga = false) : BlocoDeConteudo;
