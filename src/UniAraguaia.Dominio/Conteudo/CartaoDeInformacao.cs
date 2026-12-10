namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um cartão de informação para quem vai estudar (bolsas, visita, contato...).</summary>
public sealed record CartaoDeInformacao(string Icone, string Titulo, string Texto, Link Acao);
