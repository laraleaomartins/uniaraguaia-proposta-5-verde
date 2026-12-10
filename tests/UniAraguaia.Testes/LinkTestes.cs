using UniAraguaia.Dominio;

namespace UniAraguaia.Testes;

public class LinkTestes
{
    [Theory]
    [InlineData("https://www.faculdadearaguaia.edu.br/", true)]
    [InlineData("HTTP://exemplo.com", true)]
    [InlineData("#cursos", false)]
    [InlineData("img/logo.png", false)]
    public void Sabe_se_o_endereco_e_de_outro_site(string endereco, bool esperado)
    {
        Assert.Equal(esperado, new Link("Texto", endereco).EhExterno);
    }
}
