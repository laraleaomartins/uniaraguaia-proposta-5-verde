namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Uma foto real dos espaços da UniAraguaia, com legenda.</summary>
public sealed record FotoDeEspaco(string Imagem, string TextoAlternativo, string Legenda);
