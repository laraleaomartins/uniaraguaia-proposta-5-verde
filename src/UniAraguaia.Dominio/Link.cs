namespace UniAraguaia.Dominio;

/// <summary>Um link do site: o texto que a pessoa vê e o endereço para onde ele leva.</summary>
/// <param name="Bandeira">Imagem de bandeira mostrada ao lado do texto (ex.: UniAraguaia USA).</param>
public sealed record Link(string Texto, string Endereco, string? Bandeira = null)
{
    /// <summary>Endereço de outro site (abre em nova aba).</summary>
    public bool EhExterno => Endereco.StartsWith("http", StringComparison.OrdinalIgnoreCase);
}
