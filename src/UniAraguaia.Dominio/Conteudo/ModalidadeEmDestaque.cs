namespace UniAraguaia.Dominio.Conteudo;

/// <summary>
/// Um cartão da grade "Escolha como estudar": o nome da modalidade como aparece no cartão
/// e o complemento depois da quantidade (ex.: "cursos na Unidade Bueno").
/// </summary>
public sealed record ModalidadeEmDestaque(string Modalidade, string Titulo, string Complemento);
