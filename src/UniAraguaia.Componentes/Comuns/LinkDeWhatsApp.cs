namespace UniAraguaia.Componentes.Comuns;

/// <summary>Reconhece os links que abrem uma conversa no WhatsApp, para mostrar o ícone dele.</summary>
public static class LinkDeWhatsApp
{
    private static readonly string[] Enderecos = ["api.whatsapp.com", "wa.me/"];

    public static bool Eh(string endereco) => Enderecos.Any(endereco.Contains);
}
