using UniAraguaia.Dominio.Conteudo;
using UniAraguaia.Dominio.Repositorios;

namespace UniAraguaia.Visao;

/// <summary>
/// O que aparece igual em todas as páginas: dados da instituição, menu, portais e rodapé.
/// É montado uma vez só e entregue a cada página.
/// </summary>
public sealed class PartesComunsDoSite
{
    public PartesComunsDoSite(IConteudoRepositorio conteudo)
    {
        Instituicao = conteudo.ObterInstituicao();
        GruposDoMenu = conteudo.ListarGruposDoMenu();
        Portais = conteudo.ListarPortais();
        ColunasDoRodape = conteudo.ListarColunasDoRodape();
    }

    public Instituicao Instituicao { get; }
    public IReadOnlyList<GrupoDeLinks> GruposDoMenu { get; }
    public IReadOnlyList<Portal> Portais { get; }
    public IReadOnlyList<GrupoDeLinks> ColunasDoRodape { get; }
}
