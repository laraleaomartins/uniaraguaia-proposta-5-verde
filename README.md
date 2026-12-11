# UniAraguaia — Proposta 5 (verde)

Site completo da UniAraguaia (página inicial e todas as páginas internas copiadas do site oficial), feito em C# (.NET 10) com componentes Razor.
**Ainda é uma proposta**: a página avisa isso no topo e pede aos buscadores que não a indexem (veja "Antes de virar o site oficial", no fim).

O programa monta as páginas uma vez, no computador ou no GitHub, e grava um site estático (HTML, CSS, JavaScript e imagens).
Quem visita só baixa esses arquivos: não há servidor rodando nem banco de dados.

**Este README é o manual de manutenção.** Tudo o que pode ser mudado no site está explicado aqui: onde fica, como mudar e, nas imagens, o tamanho certo.
Nenhuma mudança comum exige programar: quase tudo é texto em arquivos `.json`, no `Textos.resx` ou arquivos de imagem.
Todo o conteúdo fica junto na pasta **`conteudo/`**, na raiz do repositório: textos em `conteudo/dados/`, imagens em `conteudo/imagens/` e vídeos em `conteudo/videos/` (mapa completo na seção 2).
Há também o **manual em PDF**, com o mesmo conteúdo e mais exemplos, em `docs/manual-de-manutencao.pdf`.

## Sumário

1. Abrir, gerar e conferir o site
2. Como mudar qualquer coisa (o caminho de sempre)
3. Textos fixos da tela
4. Cursos
5. Cartão "Inscrições" do vestibular (atualizar todo ano)
6. Os dois carrosséis da página inicial (só imagem)
7. Todas as outras imagens
8. Contatos, endereço, horário e redes sociais
9. Menu, rodapé, atalhos e portais
10. Formas de ingresso, documentos, editais, bolsas e história
11. Páginas internas
12. Cores, fontes e ícones
13. Testes e publicação
14. Antes de virar o site oficial
15. Como o código está dividido
16. Artes animadas dos cursos: como gerar e prompts prontos

## 1. Abrir, gerar e conferir o site

No Visual Studio Community:

1. Instale o Visual Studio Community 2026 com a carga **"ASP.NET e desenvolvimento Web"** e o **SDK do .NET 10**.
2. Abra o arquivo `UniAraguaia.sln`.
3. Clique com o botão direito em **UniAraguaia.Publicacao** → **Definir como Projeto de Inicialização** → **F5**.
4. O site sai na pasta `saida`, na raiz do repositório. Abra o `index.html` dela no navegador.

Pelo terminal, na pasta do repositório:

```powershell
dotnet run --project src/UniAraguaia.Publicacao -- saida
```

## 2. Como mudar qualquer coisa (o caminho de sempre)

### Onde fica cada coisa

| O que | Pasta |
|---|---|
| Contatos, menu, rodapé, atalhos e portais (vale para o site todo) | `conteudo/dados/site/` |
| Partes da página inicial (carrosséis, ingresso, editais, história…) | `conteudo/dados/pagina-inicial/` |
| Lista de cursos, modalidades e artes animadas | `conteudo/dados/cursos/` |
| Páginas internas, uma pasta por área (seção 11) | `conteudo/dados/paginas/` |
| Logos, selos e bandeira | `conteudo/imagens/marca/` |
| Fotos (prédio, espaços, formatura, quem somos) | `conteudo/imagens/fotos/` |
| Cartões e emblemas dos cursos | `conteudo/imagens/cursos/` |
| Imagens dos dois carrosséis | `conteudo/imagens/carrossel-noticias/` e `conteudo/imagens/carrossel-destaques/` |
| Artes animadas do topo dos cursos (prompts na seção 16) | `conteudo/videos/cursos/` |
| Textos fixos da tela | `src/UniAraguaia.Componentes/Recursos/Textos.resx` |
| Cores, fontes e medidas | `src/UniAraguaia.Publicacao/wwwroot/css/site.css` |

### O caminho de sempre

1. Abra o arquivo indicado neste manual e faça a mudança.
2. Gere o site (seção 1) e confira no navegador.
3. Rode os testes (seção 13). Eles avisam se algo ficou faltando, como um link que não existe.
4. Envie para a branch `main`. O GitHub publica sozinho em 1 a 3 minutos.

Cuidados com os arquivos `.json`:

- Textos ficam **entre aspas**. Itens de uma lista são separados por **vírgula**, e o último item não leva vírgula.
- Para incluir um item numa lista, copie um item que já existe e troque os valores. Para tirar, apague o bloco inteiro, de `{` a `}`.
- A ordem na lista é a ordem em que aparece no site.
- Um endereço que começa com `https://` leva a outro site e abre em nova aba. Sem `https://`, é uma página deste site (por exemplo, `portal-uniaraguaia/unidades/`). Com `#`, é um trecho da página inicial (por exemplo, `#cursos`).
- Se o site não gerar depois de uma mudança, quase sempre é uma vírgula ou uma aspa faltando. O erro mostra o arquivo e a linha.

## 3. Textos fixos da tela

Títulos, botões, avisos e frases fixas ficam todos no `src/UniAraguaia.Componentes/Recursos/Textos.resx`.
No Visual Studio, abra esse arquivo: ele aparece como uma tabela com **Nome** e **Valor**. Mude só a coluna **Valor**.
Pelo editor de texto, mude só o que está entre `<value>` e `</value>`.

Nenhum texto de tela fica escrito dentro dos componentes. Até as frases que o JavaScript mostra (como "nenhum curso encontrado") saem do `Textos.resx`.

Exemplos de textos que se mudam com frequência:

| Nome no `Textos.resx` | O que é |
|---|---|
| `RodapeDireitos` | O "© ano UniAraguaia…" do rodapé. Troque o ano em janeiro. |
| `IngressoChapeu` | O título pequeno da seção de ingresso ("Ingresso 2027"). |
| `Inscricoes…` | Os textos do cartão do vestibular (seção 5). |
| `HistoriaCredito` | O crédito das fotos da seção da história. |
| `FaixaPrototipo` | A faixa do topo que avisa que é uma proposta (seção 14). |

## 4. Cursos

Todos os cursos ficam em `conteudo/dados/cursos/cursos.json`. A lista de cursos, as contagens por modalidade ("15 cursos"), a busca e o cartão do vestibular são montados a partir dele.

```json
{
  "nome": "Administração",
  "modalidade": "presencial",
  "titulacao": "Bacharelado",
  "duracao": "4 anos - 8 semestres",
  "local": "Unidade Bueno, Goiânia",
  "apresentacao": "Frase curta que aparece na lista de cursos.",
  "inscricao": {
    "texto": "Inscrever-se",
    "endereco": "https://www.faculdadearaguaia.edu.br/vestibular-simplificado/inscrever-presencial.php?codevento=317"
  },
  "professores": 10,
  "emblema": "img/cursos/emblemas/presencial-administracao.webp",
  "pagina": "graduacao-presencial/administracao"
}
```

- `modalidade`: um destes valores: `presencial`, `semipresencial`, `ead`, `pos-graduacao`, `segunda-licenciatura`.
- `inscricao.endereco`: o link de inscrição do sistema de vestibular. **Mantenha o endereço da faculdadearaguaia com o `codevento`**. A cada novo processo seletivo, troque o número do `codevento` pelo novo.
- `professores`: número de professores mostrado no cartão do curso.
- `emblema`: o desenho do curso (seção 7). Pode ficar sem.
- `pagina`: a página interna do curso (seção 11).

### Informações do curso e corpo docente

Tudo o que aparece na página de um curso fica no arquivo dela, em `conteudo/dados/paginas/<modalidade>/<curso>.json` (por exemplo, `conteudo/dados/paginas/graduacao-presencial/biomedicina.json`):

- **Dados do topo** (unidade, titulação, duração, turno): lista `ficha`, cada item com `rotulo` e `valor`.
- **Botões do topo** ("Inscrever-se", "Falar com Consultor"): lista `acoes`. O link de inscrição segue a mesma regra do `codevento` do `cursos.json`.
- **Corpo docente:** dentro de `blocos`, procure o bloco `titulo` com o texto `CORPO DOCENTE`. Os professores são os blocos `texto` logo abaixo dele, um por professor: o nome em `<strong>…</strong>`, o cargo depois do traço e o link do Lattes depois de `<br>`. Para incluir um professor, copie o bloco de outro e troque o nome e o link. Para tirar, apague o bloco inteiro.
- **Apresentação, áreas de atuação, estágio, TCC, matriz curricular:** os outros blocos, na ordem em que aparecem.
- O número de professores do cartão da lista de cursos é o campo `professores` do `cursos.json`. Ele não é contado sozinho: atualize junto quando mudar o corpo docente.

### Passo a passo para criar um curso

1. Em `conteudo/dados/cursos/cursos.json`, copie o bloco de um curso da mesma modalidade e troque os valores (nome, duração, `codevento`, `pagina`).
2. Crie a página do curso: copie o `.json` de um curso parecido em `conteudo/dados/paginas/<modalidade>/`, dê o nome do novo curso ao arquivo e troque o `endereco`, o `titulo`, a `ficha`, os botões e os blocos.
3. Na página da modalidade (`conteudo/dados/paginas/graduacao-presencial.json`, `graduacao-semi-presencial.json` ou `graduacao-ead.json`), copie o bloco `imagem` do cartão de outro curso, troque o `link` para a página nova e o `src` para o cartão novo.
4. Faça o cartão do curso (seção 7, 1200 × 1160) e ponha em `conteudo/imagens/cursos/cartoes/`.
5. Se quiser, ponha o emblema em `conteudo/imagens/cursos/emblemas/` e a arte animada em `conteudo/videos/cursos/`, e registre a arte em `conteudo/dados/cursos/artes-dos-cursos.json` (seção 7).
6. Atualize as quantidades nos testes (abaixo), gere o site e confira a lista de cursos, a página nova e o link de inscrição.

Depois, atualize nos testes as quantidades esperadas: `tests/UniAraguaia.Testes/CatalogoDeCursosTestes.cs` (total de cursos e cursos por modalidade) e `GradeDeModalidadesTestes.cs`. Os testes existem para avisar quando um curso some sem querer. Por isso, quando a mudança é de propósito, o número esperado também muda.

### Passo a passo para tirar um curso

1. Apague o bloco dele no `conteudo/dados/cursos/cursos.json`.
2. Apague o bloco `imagem` do cartão dele na página da modalidade (passo 3 acima).
3. Apague a página dele em `conteudo/dados/paginas/<modalidade>/` e a linha dele no `artes-dos-cursos.json`, se houver.
4. Apague o cartão, o emblema e a arte animada, se não forem mais usados.
5. Ajuste os números nos testes. Os testes avisam se ficou algum link para a página apagada: procure esse link e tire.

Os nomes das modalidades ficam em `conteudo/dados/cursos/modalidades.json` (`nome` completo e `nomeCurto`, usado nos botões).
A frase de cada modalidade na grade "Escolha como estudar" fica em `conteudo/dados/pagina-inicial/modalidades-em-destaque.json` (`titulo` e `complemento`).

## 5. Cartão "Inscrições" do vestibular (atualizar todo ano)

É o cartão verde-escuro da página inicial, com o ano grande em laranja, os botões "Escolher meu curso" e "Tirar dúvidas no WhatsApp" e as modalidades com a quantidade de cursos.
Ele não é imagem: é texto, então se muda direto no `Textos.resx`.

**Todo ano, para o novo vestibular:**

1. No `Textos.resx`, troque o **Valor** de `InscricoesAno` pelo ano novo (por exemplo, de `2027` para `2028`).
2. Ainda no `Textos.resx`, procure (Ctrl+F) o ano antigo e troque nos outros textos que falam do vestibular, como `IngressoChapeu` ("Ingresso 2027").
3. Troque o slide do vestibular no carrossel de notícias por uma imagem nova com o ano novo (seção 6).
4. Em `conteudo/dados/cursos/cursos.json`, troque o `codevento` dos links de inscrição pelo do novo processo (seção 4).
5. Gere o site e confira o cartão, o carrossel e um link de inscrição.

**Os outros textos do cartão** (todos no `Textos.resx`):

| Nome | O que aparece | Exemplo |
|---|---|---|
| `InscricoesChapeu` | A palavra pequena acima do ano | Inscrições |
| `InscricoesAno` | O ano grande | 2027 |
| `InscricoesAbertas` | A etiqueta com o ponto piscando | abertas. Quando as inscrições fecharem, pode virar "em breve" ou "encerradas". |
| `InscricoesTexto` | A frase do lado direito | Escolha o curso e faça a inscrição em poucos minutos. |
| `InscricoesBotaoCurso` | O botão laranja (leva à lista de cursos) | Escolher meu curso |
| `InscricoesBotaoWhatsApp` | O botão de contorno | Tirar dúvidas no WhatsApp |

- **O número do WhatsApp** do botão é o `whatsAppIngresso` do `conteudo/dados/site/instituicao.json` (seção 8).
- **As modalidades e as quantidades** ("Presencial 15", "EaD 10"…) são contadas sozinhas a partir do `cursos.json`. Não se digita número nenhum.
- **As cores e o tamanho** ficam no `src/UniAraguaia.Publicacao/wwwroot/css/site.css`, no bloco que começa com `/* ===== cartão Inscrições`. O fundo usa as cores do site (seção 12). Ao mudar as cores do site, o cartão acompanha.
- O nome do componente (`CartaoInscricoes2027.razor`) traz o ano só como nome de arquivo. Não precisa renomear.

## 6. Os dois carrosséis da página inicial (só imagem)

Cada slide é **uma imagem pronta**, já com o texto, o logo e o botão desenhados nela.
O site só mostra a imagem e, se houver endereço, faz a imagem inteira virar link.

| Carrossel | Pasta das imagens | Lista dos slides | Tamanho da imagem |
|---|---|---|---|
| Notícias (logo abaixo do topo) | `conteudo/imagens/carrossel-noticias/` (computador) e `.../carrossel-noticias/celular/` (celular) | `conteudo/dados/pagina-inicial/noticias.json` | **1920 × 700 px** no computador e **1600 × 900 px** (16:9) no celular |
| "Viva a UniAraguaia" | `conteudo/imagens/carrossel-destaques/` | `conteudo/dados/pagina-inicial/destaques.json` | **1600 × 900 px** (formato 16:9) |

Cada slide, no `.json`, tem três campos:

```json
{
  "imagem": "img/carrossel-noticias/vestibular-2027.webp",
  "textoAlternativo": "Vestibular 2027. Inscrições abertas. Escolha o curso e faça sua inscrição.",
  "endereco": "#cursos"
}
```

- `imagem`: o caminho do arquivo. Nos `.json`, `img/` quer dizer a pasta `conteudo/imagens/`: `img/carrossel-noticias/vestibular-2027.webp` é o arquivo `conteudo/imagens/carrossel-noticias/vestibular-2027.webp`.
- `textoAlternativo`: escreva aqui **o mesmo texto que está na imagem**. É o que o leitor de tela lê para quem não enxerga, e é o que o Google entende do slide.
- `endereco` (opcional): para onde o slide leva ao ser clicado. Sem `endereco`, o slide é só imagem, sem link.

A ordem dos slides é a ordem do `.json`. Para tirar um slide, apague o bloco dele; para pôr um novo, copie um bloco e troque os três campos.

**Notícias têm duas artes por slide.** A larga (1920 × 700) aparece no computador; a de celular (1600 × 900, mesmo conteúdo arrumado em 16:9) aparece em telas de até 899 px, onde a larga ficaria baixa demais para ler. No `noticias.json`, a larga vai em `imagem` e a de celular em `imagemCelular`. Sem `imagemCelular`, o celular mostra a larga mesmo.

**A imagem nunca é cortada.** No celular ela encolhe inteira, então o texto desenhado nela fica menor: use letras grandes (título com pelo menos 70 px de altura na imagem de 1600 × 900) e deixe uma margem de uns 60 px nas bordas.

**Para usar outro formato de imagem** (por exemplo, 4:3 ou 21:9), mude as variáveis no começo do bloco "carrosséis de imagem" do `src/UniAraguaia.Publicacao/wwwroot/css/site.css`:

```css
:root{--slide-noticias-proporcao:1920/700;--slide-noticias-proporcao-celular:16/9;--slide-noticias-largura:1920px;--slide-noticias-reserva:180px;--slide-destaques-proporcao:16/9}
```

- `--slide-noticias-proporcao` e `--slide-destaques-proporcao`: largura/altura das imagens de cada carrossel. Com imagens de 1600 × 1200, por exemplo, use `4/3`. Todas as imagens de um mesmo carrossel devem ter o mesmo formato.
- `--slide-noticias-largura`: o máximo de largura que o carrossel de notícias ocupa numa tela grande. Com 1920/700, 1920px dá 700px de altura. Numa tela mais baixa, o carrossel encolhe para as setas aparecerem sem rolar (`--slide-noticias-reserva` é o espaço do topo da página mais a barra das setas). Aumente para ele ficar maior, diminua para ficar menor.

Os carrosséis passam sozinhos a cada 6 segundos e param quando a pessoa toca neles. O tempo fica no `src/UniAraguaia.Publicacao/wwwroot/js/site.js` (o número `6000`, em milésimos de segundo).

## 7. Todas as outras imagens

Todas as imagens do site são arquivos de imagem de verdade. Nenhuma é montada com código.
Use o formato **WebP** sempre que der: ele deixa o arquivo leve. PNG e JPG também funcionam.
Os tamanhos abaixo são os das imagens atuais. Use o mesmo tamanho ou maior, **na mesma proporção** (a mesma relação entre largura e altura).

### Imagens fixas: um arquivo só para todas

Os caminhos das imagens fixas (logos, selo, fotos do prédio, e-MEC) ficam juntos em `src/UniAraguaia.Componentes/Apoio/Imagens.cs`, cada um com uma nota do que é e do tamanho.
Para trocar: ponha o arquivo novo em `conteudo/imagens/` e mude o caminho no `Imagens.cs`. Ou use o mesmo nome do arquivo antigo, sem mexer no `Imagens.cs`.

| O que é | Nome no `Imagens.cs` → arquivo | Tamanho atual (px) | Cuidados |
|---|---|---|---|
| Logo colorido (topo e destaques) | `LogoColorido` → `img/marca/logo-colorido.webp` | 440 × 80 | Fundo transparente, mais ou menos 5,5 de largura para 1 de altura. |
| Logo branco (só no rodapé) | `LogoBranco` → `img/marca/logo-branco.webp` | 440 × 81 | Fundo transparente, mesma proporção do colorido. |
| Selo "Conceito 5" do MEC | `SeloMec` → `img/marca/selo-conceito-5-mec.webp` | 260 × 238 | Fundo transparente. O texto ao lado ("Conceito 5, a nota máxima do MEC") vem do `Textos.resx` (`SeloConceito`, `SeloNota`, `SeloSubtitulo`). |
| Prédio com alunos na entrada (capa e seção sobre a UniAraguaia) | `PredioComAlunos` → `img/fotos/predio-com-alunos.webp` | 800 × 900 (em pé) | O site preenche o quadro e pode cortar as bordas: deixe o prédio e o letreiro no centro. |
| Cartão do e-MEC (fim da página inicial) | `EmecCartao` → `img/marca/emec-cartao.png` | 278 × 374 | |
| QR Code do e-MEC (rodapé) | `EmecQr` → `img/marca/emec-qr.png` | 184 × 184 | Quadrado. |
| Selo Google for Education (rodapé) | `GoogleForEducation` → `img/marca/google-for-education.webp` | 220 × 129 | |

### Imagens que ficam em listas `.json`

| O que é | Onde mudar | Pasta e tamanho atual | Cuidados |
|---|---|---|---|
| Fotos do mosaico da história (fachada, formatura, secretaria, biblioteca, Sala Verde…) | `conteudo/dados/pagina-inicial/fotos-dos-espacos.json`: `imagem`, `textoAlternativo` (o que a foto mostra, para quem não enxerga) e `legenda` (a faixa escrita sobre a foto) | `img/fotos/espacos/` e `img/fotos/formatura/`, 560 × 700 (em pé, 4:5) | O site preenche um quadro em pé e pode cortar as bordas: deixe o assunto no centro. O crédito das fotos é o `HistoriaCredito` do `Textos.resx`. |
| Emblema de cada curso (lista de cursos) | campo `emblema` do curso em `conteudo/dados/cursos/cursos.json` | `img/cursos/emblemas/`, 160 de largura, altura livre | Fundo transparente. |
| Arte animada do topo das páginas de curso | `conteudo/dados/cursos/artes-dos-cursos.json` (`pagina` e `video`) | `conteudo/videos/cursos/` (no `.json`, `video/cursos/…`), vídeo MP4 1280 × 720 (16:9), nomeado com o nome do curso | Roda sem som, uma vez, quando a página abre. Mantenha o 16:9 e o arquivo leve (até uns 3 MB). |
| Bandeira ao lado de "UniAraguaia USA" | campo `bandeira` do link, em `atalhos.json`, `menu.json` e `rodape.json` | `img/marca/bandeira-estados-unidos.png`, 200 × 122 | |
| Cartões dos cursos nas páginas de graduação presencial, semipresencial e EaD | blocos `imagem` de `graduacao-presencial.json`, `graduacao-semi-presencial.json` e `graduacao-ead.json`, em `conteudo/dados/paginas/` | `img/cursos/cartoes/`, 1200 × 1160, nomeados `modalidade-curso.webp` (ex.: `presencial-direito.webp`) | Cada cartão é uma imagem só: foto no alto (1200 × 760) e, embaixo, em fundo branco, o nome do curso, o grau, a duração e o botão "Saiba mais", com margem interna. Os cartões semipresenciais e EaD têm o selo da modalidade sobre a foto. Para trocar, faça a arte nova no mesmo tamanho e substitua o arquivo com o mesmo nome. As fotos atuais são do Unsplash, licença gratuita (uso comercial permitido, sem crédito obrigatório). |
| Imagens dentro das páginas internas | blocos `imagem` do `.json` da página (campo `src`, seção 11) | A maioria ainda vem do site oficial (o `src` começa com `https://www.uniaraguaia.edu.br/`). As próprias deste site ficam em `conteudo/imagens/fotos/` | A imagem aparece inteira, na largura do texto. Para usar uma imagem própria, ponha o arquivo em `conteudo/imagens/fotos/` e troque o `src` por `img/fotos/nome-do-arquivo.webp`. |

## 8. Contatos, endereço, horário e redes sociais

Ficam em `conteudo/dados/site/instituicao.json` e aparecem em vários lugares de uma vez (topo, rodapé, botões flutuantes, cartão do vestibular):

| Campo | O que é |
|---|---|
| `unidade`, `endereco`, `horario` | Nome da unidade, endereço completo e horário de atendimento. |
| `anoDeFundacao` | Ano de fundação, mostrado no cartão de informações da página inicial. |
| `telefone` | `texto` (como aparece) e `endereco` (`tel:+55` seguido do número, só algarismos). |
| `whatsAppCentral` | WhatsApp da central de atendimento: o botão de WhatsApp dentro do menu ☰. |
| `whatsAppIngresso` | WhatsApp do ingresso: o botão verde da barra fixa no pé da tela e o botão do cartão do vestibular. O texto depois de `?text=` é a mensagem que já vem escrita, com `+` no lugar dos espaços. |
| `mapa` | Link do Google Maps do botão "Como chegar". |
| `cadastroNoEmec` | Link do cadastro da UniAraguaia no e-MEC. |
| `redesSociais` | Lista das redes sociais do rodapé. Cada uma tem `texto` (nome), `endereco` (link), `perfil` (o que aparece embaixo do nome, ex.: `@uniaraguaia`) e `icone` (`instagram`, `facebook` ou `youtube`; para outra rede, acrescente o desenho em `src/UniAraguaia.Componentes/Apoio/Icones.cs` e a cor do quadradinho no `site.css`, na regra `.rb-<icone> .i`). |

## 9. Menu, rodapé, atalhos e portais

| O que é | Arquivo | Como é |
|---|---|---|
| Menu (botão ☰ do topo) | `conteudo/dados/site/menu.json` | Grupos com `titulo` e uma lista de `links` (`texto` e `endereco`). |
| Colunas de links do rodapé | `conteudo/dados/site/rodape.json` | Mesmo formato do menu. |
| Atalhos da página inicial (Acesso rápido) | `conteudo/dados/site/atalhos.json` | `icone` (seção 12) e `link`. |
| Portais do aluno e do professor | `conteudo/dados/site/portais.json` | `link` e `descricao` (a frase pequena embaixo). |

Quando o topo mostra links (Cursos, Ingresso, Pesquisa e extensão), eles levam a trechos da página inicial, e o texto deles fica no `Textos.resx`.
O botão "Inscreva-se" do topo leva à página do Processo Seletivo.

## 10. Formas de ingresso, documentos, editais, bolsas e história

| O que é | Arquivo | Campos |
|---|---|---|
| Formas de ingresso (inscrição simplificada, ENEM, transferência, portador de diploma) | `conteudo/dados/pagina-inicial/formas-de-ingresso.json` | `icone`, `titulo`, `texto` |
| Documentos para a matrícula | `conteudo/dados/pagina-inicial/documentos-para-matricula.json` | Uma lista simples de frases. |
| Editais em destaque | `conteudo/dados/pagina-inicial/editais.json` | `rotulo` (por exemplo, "Edital 01/2026 · PDF"), `titulo` e `endereco` (o link do PDF). |
| Cartões de informação (bolsas, FIES, PROUNI…) | `conteudo/dados/pagina-inicial/cartoes-de-informacao.json` | `icone`, `titulo`, `texto` e `acoes` (os botões, cada um com `texto` e `endereco`). |
| Linha do tempo da história | `conteudo/dados/pagina-inicial/marcos-historicos.json` | `marca` (o ano grande), `titulo`, `texto` |

## 11. Páginas internas

Cada página interna (cursos, pós, portal, biblioteca, processo seletivo…) é um arquivo em `conteudo/dados/paginas/`.
As pastas e o nome do arquivo seguem o endereço da página. Por exemplo, `conteudo/dados/paginas/graduacao-presencial/direito.json` é a página `graduacao-presencial/direito/`, e `conteudo/dados/paginas/graduacao-presencial.json` é a página `graduacao-presencial/`.

Cada página tem:

- `endereco`: o endereço da página neste site.
- `area` e `titulo`: a área (por exemplo, "Graduação presencial") e o título grande.
- `ficha`: os dados em destaque, cada um com `rotulo` e `valor` (portaria, e-mail, duração, turno…).
- `acoes`: os botões do topo (por exemplo, "Inscrever-se"), cada um com `texto` e `endereco`.
- `blocos`: o conteúdo, na ordem em que aparece. Cada bloco tem um `tipo`:
  - `titulo`: um subtítulo;
  - `texto`: um parágrafo;
  - `lista`: uma lista de itens;
  - `imagem`: uma imagem (com o texto alternativo e, se quiser, um link). Para uma faixa larga, como o banner do vestibular na página de graduação presencial, acrescente `"larga": true`: a imagem sai da coluna do texto e ocupa até 1200 px;
  - `link` e `botao`: um link ou um botão;
  - `tabela`: uma tabela;
  - `matriz`: a matriz curricular (disciplinas por período);
  - `formulario`: um formulário que envia para o endereço oficial;
  - `cartao`: um cartão em destaque.

Para mudar o texto de uma página, abra o arquivo dela e mude o texto do bloco. Para criar uma página, copie uma parecida, troque o nome do arquivo e o `endereco`, e ponha um link para ela num menu ou numa lista.
Os testes avisam se algum link apontar para uma página que não existe.

### Título da aba e resumo no Google (automáticos)

- **Título da aba:** é o `titulo` da página seguido da `area` (por exemplo, "Administração – Graduação EaD | UniAraguaia"). Quando o título e a área são iguais, aparece só um. Assim o curso presencial e o EaD não ficam com o mesmo título no Google.
- **Resumo no Google:** é o começo do primeiro bloco `texto` da página que tenha pelo menos 60 letras, cortado em 155. Para mudar o resumo, mude o primeiro parágrafo da página. Página sem texto fica sem resumo, e o Google escolhe um trecho sozinho.

### Links para outros sites (revistas, órgãos, currículos)

- Use sempre o endereço com `https://` quando o site abrir assim. Os currículos Lattes, o FIES e o ProUni já estão com `https://`.
- Endereços longos escritos por extenso quebram de linha sozinhos no celular. Não é preciso encurtar.
- Revistas e sites de outras instituições mudam de endereço com o tempo. Uma vez por semestre, vale clicar nos links das páginas de periódicos. Se um não abrir, procure o nome da revista na internet e troque o `href` pelo endereço novo. Se a revista acabou, apague o trecho dela (do nome até o fim do link).

**Revisão de 11/12/2026:**

- 68 links ganharam endereço novo, conferido um a um.
- Saíram 7 revistas que deixaram de existir, sem endereço novo: LEPESPE, Equilíbrio Corporal e Saúde (Uniban), Via Esporte & Tracks, Propaganda e Marketing (em Periódicos online, Bueno), Espaços da Escola (Unijuí, em Pedagogia) e Caderno de Letras (UFRJ, em Letras).
- Na "Revista Floresta" (Periódicos de Engenharia Ambiental e Sanitária), o link levava para outra revista; agora leva para a Floresta.

**Segunda busca, também em 11/12/2026.** As 13 revistas que não tinham aberto foram procuradas de novo na internet. Três ganharam endereço novo:

- Arquivos de Ciências da Saúde da UNIPAR (Periódicos de Fisioterapia): `https://revistas.unipar.br/index.php/saude`. É o endereço que a própria revista informa ao registro internacional de revistas (ISSN) e ela publicou edições em 2026. No dia do teste o site da UNIPAR estava fora do ar; vale clicar de novo.
- Jornal Internacional de Estudos em Educação Matemática, JIEEM (Periódicos de Matemática): `https://jieem.pgsscogna.com.br/jieem`. A empresa trocou de nome (Kroton virou Cogna) e o endereço acompanhou. O site mostra uma tela "Certificando de que você não é um robô" por alguns segundos antes de abrir.
- Ingeniería Sanitaria y Ambiental, AIDIS (Periódicos online, Bueno): `https://aidisnet.org/revista/`, a página da revista da Associação Interamericana de Engenharia Sanitária e Ambiental.

**Links que continuam como estavam.** O que a busca encontrou sobre cada um:

| Revista ou site | Página | Endereço atual no site | O que se sabe |
|---|---|---|---|
| Boletim GEPEM (UFRRJ) | Periódicos de Matemática | `http://www.ufrrj.br/SEER/index.php?journal=gepem&page=index` | Revista ativa; ver o item "Boletim GEPEM" logo abaixo. |
| Equipe de Obra (PINI) | Periódicos online (Bueno) | `http://www.equipedeobra.com.br/` | O site não existe mais. A editora PINI hoje só dá acesso pela internet às revistas Téchne e aU. Candidata a sair. |
| Infraestrutura Urbana (PINI) | Periódicos online (Bueno) | `http://www.infraestruturaurbana.com.br/` | Mesma situação da Equipe de Obra. Candidata a sair. |
| Harvard Business Review Brasil | Periódicos de Gestão Comercial | `http://www.br.org/magazine` | A edição brasileira deixou de circular por volta de 2020. O endereço antigo dela (hbrbr.com.br) hoje é de outro site, sem relação. Candidata a sair. |
| Modelagem na Educação Matemática (FURB) | Periódicos de Matemática | `http://proxy.furb.br/ojs/index.php/modelagem/index` | A revista está em `https://ojsrevista.furb.br/ojs/index.php/modelagem`, mas todas as páginas pedem login: o público não consegue ler. |
| RCA - Revista de Controle e Administração (CGM-Rio) | Periódicos de Gestão Comercial | `http://www7.rio.rj.gov.br/cgm/comunicacao/publicacoes/` | Só há registros de 2005 a 2007. O site atual da Controladoria do Rio não tem a revista. Candidata a sair. |
| Revista Brasileira de Biomecânica | Periódicos online (Bueno) | `http://citrus.uspnet.usp.br/biomecan/ojs/index.php/rbb/login` | O catálogo Latindex marca a revista como inativa. Candidata a sair. |
| Revista Ciência em Movimento (IPA Metodista) | Periódicos online (Bueno) | `https://www.metodista.br/revistas/revistas-ipa/index.php/EUM/login` | O Centro Universitário Metodista IPA encerrou as atividades (aviso no site dele). Candidata a sair. |
| Revista Propaganda (link da propmark) | Periódicos de Jornalismo | `http://propmark.com.br/revista-propaganda` | A revista existe (Editora Referência), mas não tem página própria; o site propmark.com.br abre normalmente. |
| Revista do CREA-GO | Periódicos online (Bueno) | `http://www.crea-go.org.br/site/destino.php?id_menu=54` | O conselho mudou para `https://www.creago.org.br/` e não tem mais página de revista; a última edição encontrada é de 2013. |

- **UniAraguaia USA** (menu e rodapé de todas as páginas, `https://www.uniaraguaiausa.com/`): o site não respondeu. Perguntar à faculdade se ele continua existindo.
- **Boletim GEPEM:** a revista existe em `https://periodicos.ufrrj.br/index.php/gepem`, mas o certificado de segurança desse site estava vencido. Quando a universidade renovar, troque o link por esse endereço.
- **Links da própria UniAraguaia que estão quebrados também no site oficial:** relatório da CPA de 2016, Política de Privacidade versão 1.0, "Sites importantes" da biblioteca e a revista REINPG no portal de periódicos. A correção depende da faculdade publicar esses arquivos.
- **Nota do ENEM: o site oficial dá duas regras diferentes.** A página do processo seletivo diz que vale a nota dos "últimos 10 anos". A página do ENEM diz que vale a nota de 2019 em diante, com 450 pontos ou mais e sem zerar a redação. Em 11/12/2026 as duas continuavam assim no site oficial; não há edital público, e o formulário de inscrição 2027/1 não informa a regra. Este site usa a regra da página do ENEM (a mais detalhada) no cartão "Nota do ENEM" da página inicial (`formas-de-ingresso.json`) e mantém o texto oficial de cada página. Só a faculdade pode dizer qual vale.

## 12. Cores, fontes e ícones

**Cores e medidas:** ficam no começo do `src/UniAraguaia.Publicacao/wwwroot/css/site.css`, no bloco `:root`. Cada cor tem um nome e é usada no site inteiro: mude num lugar e muda em tudo.

| Nome | Cor atual | Onde aparece |
|---|---|---|
| `--verde` | `#02713A` | Verde principal: títulos, botões e links. |
| `--folha` | `#029046` | Verde mais claro, dos detalhes. |
| `--laranja` | `#F37720` | Laranja: botões de destaque e o ano do vestibular. |
| `--noite` | `#033A20` | Verde-escuro dos fundos (rodapé, carrossel, cartão do vestibular). |
| `--tinta` | `#1A2620` | Cor do texto. |

**Fontes:** títulos em Montserrat, texto corrido em Nunito e botões em Rubik, todas do Google Fonts.
Os nomes ficam nas variáveis `--f-tit`, `--f-txt` e `--f-ui` do mesmo bloco `:root`. O carregamento das fontes fica em `src/UniAraguaia.Componentes/EstruturaDoSite/MolduraDoSite.razor`.

**Ícones:** são desenhos em código (SVG), não arquivos de imagem. Ficam em `src/UniAraguaia.Componentes/Apoio/Icones.cs` e pegam a cor do texto em volta.
Nos `.json`, o campo `icone` usa um destes nomes: `seta`, `anterior`, `proximo`, `abrir`, `subir`, `menu`, `fechar`, `pessoa`, `monitor`, `livro`, `troca`, `diploma`, `externo`, `estrela`, `pino`, `relogio`, `busca`, `lapis`, `documento`, `fone`, `whatsapp`, `prancheta`, `acessibilidade`, `capelo`.
Para trocar o desenho de um ícone, substitua o conteúdo `<path ...>` dele pelo de outro ícone SVG de 24 × 24. Para criar um ícone novo, acrescente uma linha com um nome novo e use esse nome no `.json`.

## 13. Testes e publicação

```powershell
dotnet test tests/UniAraguaia.Testes/UniAraguaia.Testes.csproj
```

No Visual Studio: menu **Teste** → **Executar Todos os Testes**.
Os testes conferem os cursos, as contagens por modalidade, os links de inscrição e o site gerado.

A cada envio para a branch `main`, o GitHub Actions (`.github/workflows/publicar.yml`) compila, roda os testes, gera o site e publica no GitHub Pages.
Se um teste falhar, o site **não** é publicado e o anterior continua no ar. Veja o erro na aba **Actions** do repositório.

## 14. Antes de virar o site oficial

Três coisas existem só porque este site ainda é uma proposta:

1. **A faixa do topo** que avisa que é uma proposta: o texto é o `FaixaPrototipo` do `Textos.resx`, e a faixa é a linha `<div class="faixa" ...>` do `src/UniAraguaia.Componentes/EstruturaDoSite/MolduraDoSite.razor`. Apague essa linha.
2. **O pedido aos buscadores para não indexar**: é a linha `<meta name="robots" content="noindex, nofollow">` do mesmo arquivo. Apague essa linha para o Google mostrar o site.
3. **A descrição da página inicial no Google**: é o `PaginaDescricao` do `Textos.resx`, que hoje começa com "Protótipo do novo site…". Troque por uma frase sobre a UniAraguaia.

## 15. Como o código está dividido

```
conteudo/
  dados/                   Os textos do site em .json (site, pagina-inicial, cursos, paginas).
  imagens/                 As imagens. No site, ficam em img/ (conteudo/imagens/marca → img/marca).
  videos/                  As artes animadas dos cursos. No site, ficam em video/.
src/
  UniAraguaia.Dominio      O que é cada coisa: Curso, Modalidade, Slide, Link… e as interfaces dos repositórios.
  UniAraguaia.Conteudo     De onde vem o conteúdo: lê os arquivos .json de conteudo/dados.
  UniAraguaia.Visao        Prepara o conteúdo para a tela: ViewModels/ (uma por página) e Itens/ (cada item de lista).
  UniAraguaia.Componentes  As partes da página em Razor e o Textos.resx:
    EstruturaDoSite/         o que se repete em todas as páginas (moldura, cabeçalho, menu, rodapé, barra fixa);
    SecoesDaPaginaInicial/   cada seção da página inicial (carrosséis, cursos, ingresso, história…);
    BlocosDasPaginasInternas/ os blocos das páginas internas e o formulário;
    Comuns/                  peças pequenas usadas em vários lugares (ícone, link, selo do MEC);
    Apoio/                   código de apoio: caminhos das imagens fixas, desenhos dos ícones;
    Paginas/                 a página inicial e o modelo das páginas internas.
  UniAraguaia.Publicacao   O programa que monta as páginas e grava o site estático na pasta de saída. O CSS e o JavaScript ficam no wwwroot dele.
tests/
  UniAraguaia.Testes       Confere os cursos, a contagem por modalidade, os links de inscrição e o site gerado.
```

Cada camada só conhece a de baixo: os componentes não sabem que o conteúdo vem de JSON.
Para trocar a origem (por exemplo, um painel de administração no futuro), basta outra classe que implemente `ICursoRepositorio` e `IConteudoRepositorio`; o resto não muda.

Regras de escrita do código: nomes em português, uma classe por arquivo, e só `if` (sem `else` e sem operador ternário).

## 16. Artes animadas dos cursos: como gerar e prompts prontos

A arte do topo de cada página de curso é um vídeo curto, sem som, em que um desenho de traço branco se forma sozinho sobre o fundo verde. É a única imagem feita por inteligência artificial que o site aceita.

### Como gerar uma arte nova

1. **No Flow** (labs.google/flow): crie um vídeo em **Vídeo → Elementos** (só texto), formato **16:9**, **720p**, **8 segundos**. As primeiras 15 artes foram feitas com o modelo **Omni 1.2 Flash**.
2. **No Gemini** (alternativa): **Mais ferramentas → Criar vídeo**, formato 16:9.
3. Copie o prompt pronto do curso, mais abaixo, e cole inteiro. O mesmo prompt serve no Flow e no Gemini.
4. Confira antes de usar: o desenho deve se formar sozinho, **sem mão, sem caneta, sem letras e sem números**, com fundo verde e detalhes laranja, igual às artes que já estão no site.
5. Baixe o vídeo, dê a ele o nome do curso (por exemplo, `geografia.mp4`) e ponha em `conteudo/videos/cursos/`.
6. Em `conteudo/dados/cursos/artes-dos-cursos.json`, acrescente uma linha com a página do curso e o vídeo, copiando uma que já existe:

```json
{ "pagina": "graduacao-semi-presencial/geografia-semi", "video": "video/cursos/geografia.mp4" }
```

**O que já se aprendeu:**

- Não use o modo **Frames** (imagem de início e de fim): o resultado saiu com rabiscos e uma mão.
- Peça **formas geométricas** em vez de objetos com escrita: "blocos de alfabeto" saíram com letras.
- O modelo mais simples do Flow (Veo 3.1 Lite) **não** chegou à qualidade das 15 primeiras: três artes feitas com ele foram reprovadas.
- Gerar vídeo gasta créditos da conta. Comprar créditos é decisão de quem paga a conta.

### Curso novo, sem prompt pronto

Copie qualquer prompt abaixo e troque só o trecho depois de `SUBJECT:`: o nome do curso em inglês, dois pontos, e três ou quatro objetos que representem o curso, também em inglês. Exemplo: `SUBJECT: law: balanced scales of justice with a gavel in front and a classical greek column, orange accent on the scale pans.`

As 15 artes da graduação presencial vieram prontas do pacote inicial e o prompt delas não foi registrado. As da graduação EaD em Administração e Ciências Contábeis usam a mesma arte do curso presencial.

### Prompts prontos, um por curso

### Pedagogia

Graduação semipresencial (`graduacao-semi-presencial/pedagogia-semi`) e Segunda licenciatura (`segunda-licenciatura/segunda-licenciatura-pedagogia`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Pedagogy: an open book with a pencil, a small apple and three plain stacked toy blocks with simple geometric shapes (circle, triangle, star) on their faces.
```

### Ciências Biológicas

Graduação semipresencial (`graduacao-semi-presencial/ciencias-biologicas-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Biological Sciences: a large leaf with detailed veins, a butterfly, a round living cell with its nucleus and a magnifying glass.
```

### História

Graduação semipresencial (`graduacao-semi-presencial/historia-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: History: a classical Greek column, an hourglass, a rolled parchment scroll and a feather quill.
```

### Agroecologia

Graduação semipresencial (`graduacao-semi-presencial/agroecologia-tecnologo-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Agroecology: a young plant sprouting from rows of soil, a small sun, a water drop and a ladybug on a leaf.
```

### Geografia

Graduação semipresencial (`graduacao-semi-presencial/geografia-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Geography: a globe with meridian lines, a compass rose, a folded map and a mountain range.
```

### Gestão Ambiental

Graduação semipresencial (`graduacao-semi-presencial/gestao-ambiental-tecnologo-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Environmental Management: planet Earth cradled by two leaves, a circular recycling arrows symbol and a small wind turbine.
```

### Letras

Graduação semipresencial (`graduacao-semi-presencial/letras-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Languages and Literature: an open book with a feather quill and an ink bottle, with two empty speech bubbles floating above.
```

### Letras – Espanhol

Graduação semipresencial (`graduacao-semi-presencial/letras-espanhol-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Spanish Language and Literature: an open book with a feather quill, two empty speech bubbles, a classical Spanish guitar and a hand fan.
```

### Letras – Inglês

Graduação semipresencial (`graduacao-semi-presencial/letras-ingles-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: English Language and Literature: an open book with a feather quill, two empty speech bubbles, a teacup and a clock tower silhouette.
```

### Teologia

Graduação semipresencial (`graduacao-semi-presencial/teologia-semi`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Theology: an open book with soft rays of light rising from its pages, a dove and an olive branch.
```

### Gestão Comercial

Graduação EaD (`graduacao-ead/gestao-comercial-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Commercial Management: a shopping cart, a price tag, a storefront awning and a rising bar chart.
```

### Gestão Financeira

Graduação EaD (`graduacao-ead/gestao-financeira-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Financial Management: stacked coins, a piggy bank, a calculator and a rising line chart.
```

### Gestão Pública

Graduação EaD (`graduacao-ead/gestao-publica-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Public Management: a civic building with columns and a dome, a clipboard with checkmarks and a group of three simple person icons.
```

### Gestão de Agronegócios

Graduação EaD (`graduacao-ead/gestao-de-agronegocios-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Agribusiness Management: a tractor, wheat stalks, a grain silo and a rising bar chart.
```

### Gestão de Recursos Humanos

Graduação EaD (`graduacao-ead/gestao-de-recursos-humanos-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Human Resources Management: three simple person icons connected by lines, an ID badge and a handshake.
```

### Jornalismo

Graduação EaD (`graduacao-ead/jornalismo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Journalism: a vintage microphone, a folded newspaper with only lines for text, and a camera.
```

### Marketing - Tecnológico

Graduação EaD (`graduacao-ead/marketing-tecnologo-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Marketing: a megaphone, a target with an arrow in the center, a lightbulb and a heart icon.
```

### Publicidade e Propaganda

Graduação EaD (`graduacao-ead/publicidade-e-propaganda-ead`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Advertising: a film clapperboard, a paintbrush with a paint splash, an empty billboard frame and a star.
```

### Direito Agrário e Agronegócio

Pós-graduação (`pos/cursos/pos-graduacao-direito-agrario-e-agronegocio`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Agrarian Law and Agribusiness: scales of justice standing over a field with wheat stalks and a small tractor.
```

### Docência Universitária

Pós-graduação (`pos/cursos/docencia-universitaria`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: University Teaching: a graduation cap on a stack of books, a lectern and an empty chalkboard.
```

### Engenharia de Segurança do Trabalho

Pós-graduação (`pos/cursos/pos-graduacao-engenharia-de-seguranca-do-trabalho`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Occupational Safety Engineering: a safety hard hat, safety goggles, a shield with a check mark and a traffic cone.
```

### Fisiologia do Exercício Aplicada a Grupos Especiais e à Promoção da Saúde

Pós-graduação (`pos/cursos/pos-educacao-fisiologia-do-exercicio-aplicada-a-grupos-especiais-e-a-promocao-da-saude`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Exercise Physiology: lungs outline, a running shoe, a stopwatch and a heartbeat pulse line.
```

### Inteligência Artificial com Ênfase em Educação

Pós-graduação (`pos/cursos/inteligencia-artificial-com-enfase-em-educacao`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Artificial Intelligence in Education: a brain made of circuit lines and connected nodes, an open book and a graduation cap.
```

### MBA Gestão Estratégica Comercial e Contábil

Pós-graduação (`pos/cursos/mba-gestao-estrategica-comercial-e-contabil`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Strategic Commercial and Accounting Management: a chess knight, a pie chart, a ledger book and an upward arrow.
```

### MBA Gestão de Recursos Humanos, Departamento Pessoal e Relações Trabalhistas

Pós-graduação (`pos/cursos/mba-gestao-de-recursos-humanos-departamento-pessoal-e-relacoes-trabalhistas`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: HR, Personnel and Labor Relations: a document folder, three simple person icons, a handshake and a calendar.
```

### MBA Marketing Digital e Neurociência do Consumo

Pós-graduação (`pos/cursos/mba-marketing-digital-e-neurociencia-do-consumo`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Digital Marketing and Consumer Neuroscience: a brain outline with a small shopping cart inside, a smartphone with a heart icon and a mouse cursor.
```

### Neuropsicologia e Avaliação Psicológica

Pós-graduação (`pos/cursos/neuropsicologia-e-avaliacao-psicologica`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Neuropsychology: a human head profile outline with a brain inside, a clipboard with a checklist and a magnifying glass.
```

### Neuropsicopedagogia

Pós-graduação (`pos/cursos/neuropsicopedagogia`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Neuropsychopedagogy: a brain outline next to an open book, a pencil and a lightbulb.
```

### Psicopedagogia Institucional e Clínica

Pós-graduação (`pos/cursos/psicopedagogia-institucional-e-clinica`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Psychopedagogy: an open book with a small heart, puzzle pieces fitting together and colored pencils.
```

### Formação Pedagógica

Segunda licenciatura (`segunda-licenciatura/formacao-pedagogica`)

```text
Elegant 2D motion-graphics animation. Minimalist white line-art illustration that draws itself stroke by stroke, like an invisible pen (no visible pen, no hand, no drawing tool), on a solid deep emerald green background with a subtle radial gradient (center #038F46, edges #033333) and soft radial light rays. Clean single-weight white lines with a soft glow, a few small flat orange (#F37721) accent shapes and a few translucent mint (#CCFFCC) fills. Illustration centered in the upper two-thirds of the frame, empty green space at the bottom. After the drawing completes, the illustration gently breathes with a very slow push-in. Static camera, no text, no letters, no numbers, no logos, no people, no faces. Premium, institutional, calm and inspiring. SUBJECT: Teacher Training: an empty chalkboard with a pointer, a small stack of books, an apple and a graduation cap.
```
