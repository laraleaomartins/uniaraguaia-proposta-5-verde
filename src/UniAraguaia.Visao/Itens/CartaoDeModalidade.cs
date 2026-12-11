using UniAraguaia.Dominio.Conteudo;

namespace UniAraguaia.Visao.Itens;

/// <summary>Cartão da grade de modalidades já com a quantidade de cursos contada no catálogo.</summary>
public sealed record CartaoDeModalidade(ModalidadeEmDestaque Destaque, int Quantidade);
