namespace UniAraguaia.Dominio.Conteudo;

/// <summary>A animação desenhada do curso, que aparece no topo da página dele.</summary>
/// <param name="Pagina">Endereço da página do curso (ex.: "graduacao-presencial/odontologia").</param>
/// <param name="Video">Caminho do vídeo a partir da raiz do site.</param>
public sealed record ArteDoCurso(string Pagina, string Video);
