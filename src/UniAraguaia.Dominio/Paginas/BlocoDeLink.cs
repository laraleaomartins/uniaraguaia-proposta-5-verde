namespace UniAraguaia.Dominio.Paginas;

/// <summary>Link de destaque (ex.: cada curso da lista de inscrição do processo seletivo).</summary>
public sealed record BlocoDeLink(string Texto, string Endereco) : BlocoDeConteudo;
