namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Dados de contato e de cadastro da UniAraguaia, usados em várias partes do site.</summary>
public sealed record Instituicao
{
    public required string Unidade { get; init; }
    public required string Endereco { get; init; }
    public required string Horario { get; init; }
    public required int AnoDeFundacao { get; init; }
    public required Link Telefone { get; init; }
    public required Contato WhatsAppCentral { get; init; }
    public required Contato WhatsAppIngresso { get; init; }
    public required string Mapa { get; init; }
    public required Link CadastroNoEmec { get; init; }
    public required IReadOnlyList<RedeSocial> RedesSociais { get; init; }
}
