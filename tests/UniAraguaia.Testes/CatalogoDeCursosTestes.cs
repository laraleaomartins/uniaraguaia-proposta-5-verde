using UniAraguaia.Conteudo;
using UniAraguaia.Visao.Itens;
using UniAraguaia.Visao.ViewModels;

namespace UniAraguaia.Testes;

/// <summary>Confere se a lista de cursos carregada bate com o site oficial.</summary>
public class CatalogoDeCursosTestes
{
    private static CatalogoDeCursosViewModel CriarCatalogo() =>
        new(new RepositorioDeCursos(LeitorDeJson.DaPastaDoPrograma()));

    [Fact]
    public void Carrega_os_48_cursos()
    {
        Assert.Equal(48, CriarCatalogo().TotalDeCursos);
    }

    [Theory]
    [InlineData("presencial", 15)]
    [InlineData("semipresencial", 10)]
    [InlineData("ead", 10)]
    [InlineData("pos-graduacao", 11)]
    [InlineData("segunda-licenciatura", 2)]
    public void Cada_modalidade_tem_a_quantidade_certa_de_cursos(string modalidade, int quantidadeEsperada)
    {
        var aba = CriarCatalogo().Modalidades.Single(item => item.Modalidade.Chave == modalidade);

        Assert.Equal(quantidadeEsperada, aba.Quantidade);
    }

    [Fact]
    public void Toda_graduacao_leva_para_a_inscricao_com_o_codigo_do_evento()
    {
        var semCodigo = CriarCatalogo().Cursos
            .Where(item => item.Modalidade.EhGraduacao)
            .Where(item => !item.Curso.Inscricao.Endereco.Contains("codevento=", StringComparison.Ordinal))
            .Select(item => item.Curso.Nome);

        Assert.Empty(semCodigo);
    }

    [Fact]
    public void Pos_e_segunda_licenciatura_levam_ao_WhatsApp_da_central()
    {
        var foraDoWhatsApp = CriarCatalogo().Cursos
            .Where(item => !item.Modalidade.EhGraduacao)
            .Where(item => !item.Curso.Inscricao.Endereco.StartsWith("https://wa.me/", StringComparison.Ordinal))
            .Select(item => item.Curso.Nome);

        Assert.Empty(foraDoWhatsApp);
    }

    [Fact]
    public void A_primeira_aba_aberta_e_a_graduacao_presencial()
    {
        Assert.Equal("presencial", CriarCatalogo().ModalidadeInicial);
    }
}
