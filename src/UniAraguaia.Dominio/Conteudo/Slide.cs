namespace UniAraguaia.Dominio.Conteudo;

/// <summary>
/// Um slide de carrossel: uma imagem pronta (com o texto já desenhado nela) e, se quiser, um link.
/// Para trocar, basta pôr a nova imagem na pasta do carrossel e apontar para ela no JSON.
/// </summary>
/// <param name="Imagem">Caminho da imagem, a partir de wwwroot (ex.: "img/carrossel-noticias/vestibular-2027.webp").</param>
/// <param name="TextoAlternativo">O que está escrito e mostrado na imagem, para quem usa leitor de tela.</param>
/// <param name="Endereco">Para onde o slide leva ao ser clicado. Vazio ou ausente: o slide não é link.</param>
/// <param name="ImagemCelular">Versão da imagem para celular (opcional). Sem ela, o celular mostra a mesma imagem.</param>
public sealed record Slide(string Imagem, string TextoAlternativo, string? Endereco = null, string? ImagemCelular = null)
{
    public bool TemImagemCelular => !string.IsNullOrWhiteSpace(ImagemCelular);

    public bool TemLink => !string.IsNullOrWhiteSpace(Endereco);

    public Link Link => new(TextoAlternativo, Endereco ?? string.Empty);
}
