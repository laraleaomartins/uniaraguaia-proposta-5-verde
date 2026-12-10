namespace UniAraguaia.Dominio.Paginas;

/// <param name="Nivel">Nível do título no site oficial (1 a 6).</param>
public sealed record BlocoDeTitulo(int Nivel, string Texto) : BlocoDeConteudo;
