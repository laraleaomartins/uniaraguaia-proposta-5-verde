# UniAraguaia — Proposta 5 (verde)

Protótipo navegável da página inicial do novo site da UniAraguaia, feito em C# (.NET 10) com componentes Razor.
**Não é o site oficial**: a página avisa isso no topo e pede aos buscadores que não a indexem.

O programa monta a página uma vez, no computador ou no GitHub, e grava um site estático (HTML, CSS, JavaScript e imagens).
Quem visita só baixa esses arquivos: não há servidor rodando nem banco de dados.

## Abrir no Visual Studio Community

1. Instale o Visual Studio Community 2026 com a carga **"ASP.NET e desenvolvimento Web"** e o **SDK do .NET 10**.
2. Abra o arquivo `UniAraguaia.sln`.
3. Clique com o botão direito em **UniAraguaia.Publicacao** → **Definir como Projeto de Inicialização** → **F5**.
4. O site sai na pasta `saida`, na raiz do repositório. Abra o `index.html` dela no navegador.

Pelo terminal, na pasta do repositório:

```powershell
dotnet run --project src/UniAraguaia.Publicacao -- saida
```

## Onde mudar cada coisa

| Quero mudar…                                   | Arquivo                                                   |
|-----------------------------------------------|-----------------------------------------------------------|
| Uma frase fixa da tela (títulos, botões, avisos) | `src/UniAraguaia.Componentes/Recursos/Textos.resx`        |
| Os cursos (nome, duração, link de inscrição)   | `src/UniAraguaia.Conteudo/Dados/cursos.json`              |
| Notícias, modalidades, menu, rodapé, editais…  | o `.json` de mesmo nome em `src/UniAraguaia.Conteudo/Dados` |
| Cores, espaçamentos, tamanhos                  | `src/UniAraguaia.Publicacao/wwwroot/css/site.css`         |
| Comportamento (busca, carrosséis, menu)        | `src/UniAraguaia.Publicacao/wwwroot/js/site.js`           |
| Imagens                                        | `src/UniAraguaia.Publicacao/wwwroot/img`                  |

Nenhum texto de tela fica escrito dentro dos componentes: frases fixas vêm do `Textos.resx`, listas vêm dos `.json`.
Até os textos que o JavaScript mostra (como "nenhum curso encontrado") saem do `Textos.resx` e chegam à página prontos.

## Como o código está dividido

```
src/
  UniAraguaia.Dominio      O que é cada coisa: Curso, Modalidade, Notícia, Link… e as interfaces dos repositórios.
  UniAraguaia.Conteudo     De onde vem o conteúdo: lê os arquivos .json da pasta Dados.
  UniAraguaia.Visao        Prepara o conteúdo para a tela (ViewModels): conta cursos por modalidade, ordena, junta.
  UniAraguaia.Componentes  As seções da página em Razor (Cabeçalho, Catálogo de cursos, Rodapé…) e o Textos.resx.
  UniAraguaia.Publicacao   O programa que monta a página e grava o site estático na pasta de saída.
tests/
  UniAraguaia.Testes       Confere os 48 cursos, a contagem por modalidade, os links de inscrição e o site gerado.
```

Cada camada só conhece a de baixo: os componentes não sabem que o conteúdo vem de JSON.
Para trocar a origem (por exemplo, um painel de administração no futuro), basta outra classe que implemente `ICursoRepositorio` e `IConteudoRepositorio`; o resto não muda.

Regras de escrita do código: nomes em português, uma classe por arquivo, e só `if` (sem `else` e sem operador ternário).

## Testes

```powershell
dotnet test tests/UniAraguaia.Testes/UniAraguaia.Testes.csproj
```

No Visual Studio: menu **Teste** → **Executar Todos os Testes**.

## Publicação

A cada envio para a branch `main`, o GitHub Actions (`.github/workflows/publicar.yml`) compila, roda os testes, gera o site e publica no GitHub Pages.
