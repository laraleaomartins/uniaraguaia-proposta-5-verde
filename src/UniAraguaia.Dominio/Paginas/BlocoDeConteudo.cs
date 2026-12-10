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
[JsonDerivedType(typeof(BlocoDeMatriz), "matriz")]
[JsonDerivedType(typeof(BlocoDeCartao), "cartao")]
public abstract record BlocoDeConteudo;
