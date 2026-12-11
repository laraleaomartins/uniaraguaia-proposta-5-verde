namespace UniAraguaia.Componentes.Comuns;

/// <summary>Desenhos (SVG) dos ícones do site, pelo nome.</summary>
public static class Icones
{
    private static readonly IReadOnlyDictionary<string, string> Desenhos = new Dictionary<string, string>
    {
        ["seta"] = "<path d=\"M5 12h14M13 6l6 6-6 6\"/>",
        ["anterior"] = "<path d=\"M15 6l-6 6 6 6\"/>",
        ["proximo"] = "<path d=\"M9 6l6 6-6 6\"/>",
        ["abrir"] = "<path d=\"M6 9l6 6 6-6\"/>",
        ["subir"] = "<path d=\"M6 15l6-6 6 6\"/>",
        ["menu"] = "<path d=\"M4 8h16M4 16h16\"/>",
        ["fechar"] = "<path d=\"M6 6l12 12M18 6L6 18\"/>",
        ["pessoa"] = "<circle cx=\"12\" cy=\"8\" r=\"4\"/><path d=\"M4 21c1.5-4 4.5-6 8-6s6.5 2 8 6\"/>",
        ["monitor"] = "<rect x=\"3\" y=\"4\" width=\"18\" height=\"12\" rx=\"2\"/><path d=\"M8 20h8M12 16v4\"/>",
        ["livro"] = "<path d=\"M4 19V5a2 2 0 0 1 2-2h14v14H6a2 2 0 0 0-2 2zm0 0a2 2 0 0 0 2 2h14\"/>",
        ["troca"] = "<path d=\"M4 8h13l-3-3M20 16H7l3 3\"/>",
        ["diploma"] = "<rect x=\"3\" y=\"5\" width=\"18\" height=\"12\" rx=\"2\"/><path d=\"M7 9h10M7 13h5\"/>",
        ["externo"] = "<path d=\"M14 4h6v6M20 4l-9 9\"/><path d=\"M18 14v5a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h5\"/>",
        ["estrela"] = "<path d=\"M12 3l2.7 5.6 6.1.9-4.4 4.3 1 6.1L12 17l-5.4 2.9 1-6.1-4.4-4.3 6.1-.9z\"/>",
        ["pino"] = "<path d=\"M12 21s-7-6.2-7-11.5a7 7 0 0 1 14 0C19 14.8 12 21 12 21z\"/><circle cx=\"12\" cy=\"9.5\" r=\"2.5\"/>",
        ["relogio"] = "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M12 7v5l3 2\"/>",
        ["busca"] = "<circle cx=\"11\" cy=\"11\" r=\"7\"/><path d=\"M20 20l-4-4\"/>",
        ["lapis"] = "<path d=\"M4 20h4L19 9l-4-4L4 16z\"/><path d=\"M13 7l4 4\"/>",
        ["documento"] = "<path d=\"M6 3h8l4 4v14H6z\"/><path d=\"M14 3v4h4M9 13l2 2 4-4\"/>",
        ["fone"] = "<path d=\"M5 4h4l2 5-2.5 1.5a11 11 0 0 0 5 5L15 13l5 2v4a2 2 0 0 1-2 2A16 16 0 0 1 3 6a2 2 0 0 1 2-2\"/>",
        ["whatsapp"] = "<path d=\"M4 20l1.4-4.2A8 8 0 1 1 8.4 19z\"/><path d=\"M9 9.5c.4 2 2.1 3.9 4.5 4.6l1-1.2 1.8.8-.4 1.6c-3.7.3-7.3-3.3-7-7l1.6-.4.8 1.8z\"/>",
        ["prancheta"] = "<rect x=\"5\" y=\"4\" width=\"14\" height=\"17\" rx=\"2\"/><path d=\"M9 4h6v3H9zM8.5 12l2.5 2.5 4.5-4.5\"/>",
        ["acessibilidade"] = "<circle cx=\"12\" cy=\"4.5\" r=\"2\"/><path d=\"M5 8.5l7 1.5 7-1.5M12 10v5l-3.5 6M12 15l3.5 6\"/>",
        ["capelo"] = "<path d=\"M2 9l10-5 10 5-10 5z\"/><path d=\"M6 11v5c0 1.6 2.7 3 6 3s6-1.4 6-3v-5\"/>",
        ["instagram"] = "<rect x=\"3.5\" y=\"3.5\" width=\"17\" height=\"17\" rx=\"5\"/><circle cx=\"12\" cy=\"12\" r=\"4\"/><circle cx=\"17.2\" cy=\"6.8\" r=\"1\" fill=\"currentColor\" stroke=\"none\"/>",
        ["facebook"] = "<path d=\"M14.5 8.5H17V4.8h-2.8c-2.6 0-4 1.6-4 4.1v2.3H7.6V15h2.6v6h3.9v-6h2.6l.5-3.8h-3.1V9.3c0-.5.3-.8.4-.8z\"/>",
        ["youtube"] = "<rect x=\"2.5\" y=\"5.5\" width=\"19\" height=\"13\" rx=\"4\"/><path d=\"M10.2 9.3v5.4l4.6-2.7z\" fill=\"currentColor\"/>",
    };

    public static string Desenho(string nome)
    {
        if (!Desenhos.TryGetValue(nome, out var desenho))
        {
            throw new KeyNotFoundException($"Não existe ícone com o nome \"{nome}\".");
        }

        return desenho;
    }
}
