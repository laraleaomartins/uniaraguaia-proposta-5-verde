namespace UniAraguaia.Dominio.Paginas;

/// <summary>
/// Cartão com ícone no lugar de uma imagem do oficial que não carrega. Com endereço, o cartão é um link;
/// sem endereço, é o título do que vem logo abaixo.
/// </summary>
/// <param name="Icone">Nome do ícone (ver Icones.cs).</param>
public sealed record BlocoDeCartao(string Icone, string Texto, string? Endereco) : BlocoDeConteudo;
