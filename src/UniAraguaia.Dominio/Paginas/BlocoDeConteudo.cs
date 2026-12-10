using System.Text.Json.Serialization;

namespace UniAraguaia.Dominio.Paginas;

/// <summary>
/// Um pedaço do conteúdo de uma página, na ordem em que aparece. O campo "tipo" do JSON diz qual é.
/// Os textos com marcação (Html, Itens, células) trazem só negrito, itálico, quebra de linha e links.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "tipo")]
[JsonDerivedType(typeof(BlocoDeTitulo), "titulo")]
[JsonDerivedType(typeof(BlocoDeTexto), "texto")]
[JsonDerivedType(typeof(BlocoDeLista), "lista")]
[JsonDerivedType(typeof(BlocoDeImagem), "imagem")]
[JsonDerivedType(typeof(BlocoDeBotao), "botao")]
[JsonDerivedType(typeof(BlocoDeLink), "link")]
[JsonDerivedType(typeof(BlocoDeTabela), "tabela")]
[JsonDerivedType(typeof(BlocoDeFormulario), "formulario")]
public abstract record BlocoDeConteudo;

/// <param name="Nivel">Nível do título no site oficial (1 a 6).</param>
public sealed record BlocoDeTitulo(int Nivel, string Texto) : BlocoDeConteudo;

public sealed record BlocoDeTexto(string Html) : BlocoDeConteudo;

public sealed record BlocoDeLista(bool Ordenada, IReadOnlyList<string> Itens) : BlocoDeConteudo;

/// <param name="Link">Para onde a imagem leva quando é tocada, se levar.</param>
public sealed record BlocoDeImagem(string Src, string Alt, string? Link = null) : BlocoDeConteudo;

public sealed record BlocoDeBotao(string Texto, string Endereco) : BlocoDeConteudo;

/// <summary>Link de destaque (ex.: cada curso da lista de inscrição do processo seletivo).</summary>
public sealed record BlocoDeLink(string Texto, string Endereco) : BlocoDeConteudo;

public sealed record BlocoDeTabela(IReadOnlyList<IReadOnlyList<string>> Linhas) : BlocoDeConteudo;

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

/// <param name="Valor">Valor já preenchido (usado nos campos ocultos que o site oficial espera).</param>
public sealed record CampoDeFormulario(
    string Nome,
    string Id,
    string Tipo,
    string Rotulo,
    string Placeholder,
    bool Obrigatorio,
    string Valor,
    IReadOnlyList<OpcaoDeCampo>? Opcoes = null)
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

public sealed record OpcaoDeCampo(string Valor, string Texto);
