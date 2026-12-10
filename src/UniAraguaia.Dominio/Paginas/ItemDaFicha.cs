namespace UniAraguaia.Dominio.Paginas;

/// <summary>Um dado curto da ficha do curso. O valor pode ter link (ex.: o e-mail da coordenação).</summary>
public sealed record ItemDaFicha(string Rotulo, string Valor);
