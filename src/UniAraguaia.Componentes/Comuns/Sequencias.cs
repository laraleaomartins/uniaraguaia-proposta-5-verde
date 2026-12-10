namespace UniAraguaia.Componentes.Comuns;

/// <summary>Ajuda para as listas que precisam saber a posição de cada item (para numerar ou escalonar a animação).</summary>
public static class Sequencias
{
    public static IEnumerable<(T Item, int Posicao)> ComPosicao<T>(this IEnumerable<T> itens) =>
        itens.Select((item, posicao) => (item, posicao));
}
