namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um botão do "Acesso rápido" logo abaixo do topo.</summary>
/// <param name="Icone">Nome do ícone (ver Icones no projeto de componentes).</param>
public sealed record Atalho(string Icone, Link Link);
