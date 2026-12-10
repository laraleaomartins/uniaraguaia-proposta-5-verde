namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um edital aberto de pesquisa ou extensão, publicado em PDF.</summary>
public sealed record Edital(string Rotulo, string Titulo, string Endereco)
{
    public Link Link => new(Titulo, Endereco);
}
