namespace UniAraguaia.Dominio.Paginas;

/// <summary>
/// Formulário que envia os dados para o mesmo endereço do site oficial (ouvidoria, Minha Biblioteca...).
/// </summary>
/// <param name="Acao">Endereço oficial que recebe os dados. Vazio quando o oficial envia para a própria página.</param>
/// <param name="Envio">Texto do botão de enviar.</param>
public sealed record BlocoDeFormulario(
    string Acao,
    string Metodo,
    string Id,
    IReadOnlyList<CampoDeFormulario> Campos,
    IReadOnlyList<string> Textos,
    string Envio) : BlocoDeConteudo;
