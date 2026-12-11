namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Rede social da faculdade: nome, endereço, perfil mostrado embaixo do nome (ex.: @uniaraguaia) e o ícone (nome em Icones.cs).</summary>
public sealed record RedeSocial(string Texto, string Endereco, string Perfil, string Icone)
{
    public Link Link => new(Texto, Endereco);
}
