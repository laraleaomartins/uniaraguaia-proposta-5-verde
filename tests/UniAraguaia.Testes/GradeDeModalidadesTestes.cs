using UniAraguaia.Publicacao;

namespace UniAraguaia.Testes;

/// <summary>Confere os cartões de "Escolha como estudar" e a faixa de cursos que corre no topo.</summary>
public class GradeDeModalidadesTestes
{
    [Fact]
    public void Ha_um_cartao_para_cada_modalidade_com_a_quantidade_do_catalogo()
    {
        var pagina = MontagemDaPagina.CriarPaginaInicial();

        var quantidades = pagina.CartoesDeModalidade.Select(cartao => cartao.Quantidade);

        Assert.Equal([15, 10, 10, 11, 2], quantidades);
    }

    [Fact]
    public void A_faixa_que_corre_mostra_os_15_cursos_presenciais()
    {
        var pagina = MontagemDaPagina.CriarPaginaInicial();

        Assert.Equal(15, pagina.Catalogo.NomesDaModalidadeInicial.Count);
        Assert.Equal("Administração", pagina.Catalogo.NomesDaModalidadeInicial[0]);
    }
}
