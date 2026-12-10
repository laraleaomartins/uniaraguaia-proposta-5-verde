namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um portal de acesso (aluno, EaD, professor, biblioteca) com a explicação do que tem nele.</summary>
public sealed record Portal(Link Link, string Descricao);
