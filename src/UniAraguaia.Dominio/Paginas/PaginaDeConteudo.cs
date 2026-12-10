namespace UniAraguaia.Dominio.Paginas;

/// <summary>
/// Uma página interna do site (curso, portal, egresso...), com o texto oficial da UniAraguaia
/// guardado em blocos, na mesma ordem do site publicado.
/// </summary>
public sealed record PaginaDeConteudo
{
    private const string TipoCurso = "curso";

    /// <summary>Onde a página fica no site novo, sem barra no começo (ex.: "graduacao-presencial/odontologia").</summary>
    public required string Endereco { get; init; }

    /// <summary>Endereço da mesma página no site oficial, de onde o texto foi copiado.</summary>
    public required string EnderecoOficial { get; init; }

    /// <summary>Parte do site a que a página pertence (ex.: "Graduação presencial").</summary>
    public required string Area { get; init; }

    public required string Titulo { get; init; }

    /// <summary>"curso" para a página de um curso; "texto" para as demais.</summary>
    public required string Tipo { get; init; }

    /// <summary>Dados curtos do curso (duração, turno, unidade...), mostrados em destaque no topo.</summary>
    public IReadOnlyList<ItemDaFicha> Ficha { get; init; } = [];

    /// <summary>Botões principais da página (inscrição, falar com consultor).</summary>
    public IReadOnlyList<Link> Acoes { get; init; } = [];

    public IReadOnlyList<BlocoDeConteudo> Blocos { get; init; } = [];

    public bool EhCurso => Tipo == TipoCurso;

    /// <summary>O endereço como link: a pasta da página, terminada em "/" (ex.: "portal-uniaraguaia/quem-somos/").</summary>
    public string EnderecoDaPasta => $"{Endereco}/";

    /// <summary>
    /// Caminho de volta à raiz do site, contado pelas pastas do endereço:
    /// "pos/cursos/docencia-universitaria" fica três pastas abaixo, então volta "../../../".
    /// </summary>
    public string CaminhoAteARaiz => string.Concat(Enumerable.Repeat("../", Endereco.Split('/').Length));
}
