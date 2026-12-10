using System.Globalization;

namespace UniAraguaia.Componentes.Comuns;

/// <summary>Atraso de entrada dos itens de uma lista: cada um aparece um pouquinho depois do anterior.</summary>
public static class Animacao
{
    /// <summary>Ex.: passo de 0,08 s → "0.00s", "0.08s", "0.16s"...</summary>
    public static string Atraso(int posicao, double passoEmSegundos) =>
        (posicao * passoEmSegundos).ToString("0.00", CultureInfo.InvariantCulture) + "s";
}
