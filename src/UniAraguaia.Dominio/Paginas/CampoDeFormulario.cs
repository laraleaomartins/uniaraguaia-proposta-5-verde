namespace UniAraguaia.Dominio.Paginas;

/// <param name="Valor">Valor já preenchido (usado nos campos ocultos que o site oficial espera).</param>
public sealed record CampoDeFormulario(
    string Nome,
    string Id,
    string Tipo,
    string Rotulo,
    string Placeholder,
    bool Obrigatorio,
    string Valor)
{
    /// <summary>O texto que explica o campo: o rótulo do oficial ou, sem ele, a dica de preenchimento.</summary>
    public string TextoDoRotulo
    {
        get
        {
            if (Rotulo.Length > 0)
            {
                return Rotulo.TrimEnd(':', ' ');
            }

            return Placeholder.TrimEnd(':', ' ', '*');
        }
    }
}
