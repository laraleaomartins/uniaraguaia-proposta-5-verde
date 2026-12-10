namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um cartão de informação para quem vai estudar (bolsas, visita, contato...).</summary>
/// <param name="Acoes">Os links do cartão; quase sempre um só (o de bolsas tem FIES e PROUNI).</param>
public sealed record CartaoDeInformacao(string Icone, string Titulo, string Texto, IReadOnlyList<Link> Acoes);
