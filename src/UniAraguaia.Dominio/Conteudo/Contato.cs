namespace UniAraguaia.Dominio.Conteudo;

/// <summary>Um canal de atendimento (telefone ou WhatsApp) e para que ele serve.</summary>
public sealed record Contato(Link Link, string Finalidade);
