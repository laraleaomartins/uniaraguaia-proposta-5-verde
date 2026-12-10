/* Interações da página inicial da UniAraguaia.
   Cada bloco cuida de uma parte da tela. Os textos mostrados vêm do arquivo de recursos
   (Textos.resx), enviados pela página no bloco <script id="textos-script">. */

const buscar = (seletor, dentro = document) => dentro.querySelector(seletor);
const buscarTodos = (seletor, dentro = document) => [...dentro.querySelectorAll(seletor)];
const lerJson = id => JSON.parse(document.getElementById(id).textContent);
const preferePoucoMovimento = () => matchMedia('(prefers-reduced-motion: reduce)').matches;
const jeitoDeRolar = () => {
  if (preferePoucoMovimento()) {
    return 'auto';
  }
  return 'smooth';
};
const formatar = (modelo, ...valores) => valores.reduce((texto, valor, posicao) => texto.replace(`{${posicao}}`, valor), modelo);
const semAcento = texto => texto.normalize('NFD').replace(/[̀-ͯ]/g, '').toLowerCase();
const seHouver = (valor, montar) => {
  if (!valor) {
    return '';
  }
  return montar(valor);
};
const protegerHtml = texto => String(texto).replace(/[&<>"]/g, letra => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[letra]));

const TEXTOS = lerJson('textos-script');

/* Faz a ação uma única vez para cada elemento, quando ele entra na tela. */
function quandoAparecer(elementos, acao, opcoes) {
  const observador = new IntersectionObserver(entradas => entradas.forEach(entrada => {
    if (!entrada.isIntersecting) {
      return;
    }
    observador.unobserve(entrada.target);
    acao(entrada.target);
  }), opcoes);
  elementos.forEach(elemento => observador.observe(elemento));
}

/* Motor comum dos carrosséis: anda de um em um, dá a volta no fim, passa sozinho a cada 6 segundos
   (menos para quem pediu pouco movimento) e avisa qual item está na vez. */
function criarCarrossel({ trilho, quantidade, larguraDoPasso, aoMudar }) {
  let atual = 0;
  let relogio = null;
  const marcar = posicao => {
    atual = posicao;
    aoMudar(posicao);
  };
  const irPara = posicao => {
    const destino = (posicao + quantidade) % quantidade;
    trilho.scrollTo({ left: destino * larguraDoPasso(), behavior: jeitoDeRolar() });
    marcar(destino);
  };
  const parar = () => clearInterval(relogio);
  const rodar = () => {
    parar();
    if (!preferePoucoMovimento()) {
      relogio = setInterval(() => irPara(atual + 1), 6000);
    }
  };

  trilho.addEventListener('scroll', () => {
    const posicao = Math.round(trilho.scrollLeft / larguraDoPasso());
    if (posicao !== atual) {
      marcar(posicao);
    }
  }, { passive: true });
  marcar(0);
  return { irPara, avancar: () => irPara(atual + 1), voltar: () => irPara(atual - 1), parar, rodar };
}
const CURSOS = lerJson('dados-cursos');

/* ---------- menu lateral ---------- */
function prepararMenu() {
  const menu = buscar('#menu');
  const abrir = () => {
    menu.hidden = false;
    requestAnimationFrame(() => menu.classList.add('on'));
    document.body.classList.add('trava');
    buscar('.menu-x').focus();
  };
  const fechar = () => {
    menu.classList.remove('on');
    document.body.classList.remove('trava');
    setTimeout(() => { menu.hidden = true; }, 250);
  };

  buscarTodos('[data-menu-abre]').forEach(botao => botao.addEventListener('click', abrir));
  buscarTodos('[data-menu-fecha],[data-fecha-menu]').forEach(botao => botao.addEventListener('click', fechar));
  addEventListener('keydown', evento => {
    if (evento.key === 'Escape' && !menu.hidden) {
      fechar();
    }
  });
}

/* ---------- catálogo: abas de modalidade e busca pelo nome ---------- */
function prepararCatalogo() {
  let modalidade = buscar('button[data-mod]')?.dataset.mod ?? '';
  let busca = '';

  const textoDaContagem = quantidade => {
    if (!busca) {
      return formatar(TEXTOS.contagem, quantidade);
    }
    if (quantidade === 0) {
      return formatar(TEXTOS.buscaNenhum, busca);
    }
    if (quantidade === 1) {
      return formatar(TEXTOS.buscaUm, busca);
    }
    return formatar(TEXTOS.buscaVarios, quantidade, busca);
  };

  const cursoAparece = item => {
    if (busca) {
      return item.dataset.nome.includes(busca);
    }
    return item.dataset.mod === modalidade;
  };

  const filtrar = () => {
    let quantidade = 0;
    buscarTodos('[data-mod][data-nome]').forEach(item => {
      const aparece = cursoAparece(item);
      item.hidden = !aparece;
      if (aparece) {
        quantidade++;
      }
    });
    buscarTodos('[data-conta]').forEach(contagem => { contagem.textContent = textoDaContagem(quantidade); });
    buscarTodos('button[data-mod]').forEach(aba => aba.setAttribute('aria-pressed', String(!busca && aba.dataset.mod === modalidade)));
  };

  const escolherModalidade = chave => {
    modalidade = chave;
    busca = '';
    buscarTodos('[data-busca]').forEach(campo => { campo.value = ''; });
    filtrar();
  };

  buscarTodos('button[data-mod]').forEach(aba => aba.addEventListener('click', () => escolherModalidade(aba.dataset.mod)));
  buscarTodos('[data-ir-mod]').forEach(link => link.addEventListener('click', () => escolherModalidade(link.dataset.irMod)));
  buscarTodos('[data-busca]').forEach(campo => campo.addEventListener('input', () => {
    busca = semAcento(campo.value.trim());
    filtrar();
  }));
  filtrar();
}

/* ---------- folha de detalhes do curso ---------- */
function prepararFolhaDoCurso() {
  const folha = buscar('#folha');
  const corpo = buscar('.folha-corpo');

  const linhaDaFicha = (rotulo, valor) => seHouver(valor, texto => `<li><span>${rotulo}</span><strong>${protegerHtml(texto)}</strong></li>`);
  const emblema = curso => seHouver(curso.emblema, imagem => `<img src="${imagem}" alt="" width="64" height="64">`);
  const apresentacao = curso => seHouver(curso.apresentacao, texto => `<p class="f-txt">${protegerHtml(texto)}</p>`);
  const professores = curso => seHouver(curso.professores, total => `<p class="f-prof">${formatar(TEXTOS.folhaProfessores, total)}</p>`);

  const abrir = posicao => {
    const curso = CURSOS[posicao];
    const ficha = linhaDaFicha(TEXTOS.folhaTitulacao, curso.titulacao)
      + linhaDaFicha(TEXTOS.folhaDuracao, curso.duracao)
      + linhaDaFicha(TEXTOS.folhaLocal, curso.local);

    corpo.innerHTML = `
      <div class="f-topo">${emblema(curso)}<div><span class="f-chip">${protegerHtml(curso.modalidade)}</span><h2 id="folha-tit">${protegerHtml(curso.nome)}</h2></div></div>
      <ul class="f-ficha">${ficha}</ul>${apresentacao(curso)}${professores(curso)}
      <div class="f-acoes">
        <a class="f-bt f-bt1" href="${curso.enderecoDaInscricao}" target="_blank" rel="noopener">${protegerHtml(curso.textoDaInscricao)}</a>
        <a class="f-bt f-bt2" href="${TEXTOS.enderecoWhatsApp}" target="_blank" rel="noopener">${TEXTOS.folhaWhatsApp}</a>
        <a class="f-link" href="#nao-prototipada">${TEXTOS.folhaPaginaCompleta}</a>
      </div>`;
    folha.showModal();
    document.body.classList.add('trava');
  };

  folha.addEventListener('close', () => document.body.classList.remove('trava'));
  folha.addEventListener('click', evento => {
    if (evento.target === folha) {
      folha.close();
    }
  });
  buscar('[data-folha-fecha]').addEventListener('click', () => folha.close());
  document.addEventListener('click', evento => {
    const botao = evento.target.closest('[data-curso]');
    if (botao) {
      abrir(Number(botao.dataset.curso));
    }
  });
}

/* ---------- carrossel de notícias do topo ---------- */
function prepararNoticias() {
  const trilho = buscar('[data-nt]');
  if (!trilho) {
    return;
  }
  const slides = [...trilho.children];
  const pontos = buscarTodos('.nt-p');
  const caixa = trilho.closest('.nt');
  const carrossel = criarCarrossel({
    trilho,
    quantidade: slides.length,
    larguraDoPasso: () => trilho.clientWidth,
    aoMudar: posicao => {
      slides.forEach((slide, indice) => slide.classList.toggle('on', indice === posicao));
      pontos.forEach((ponto, indice) => ponto.toggleAttribute('aria-current', indice === posicao));
    },
  });
  const eRecomecar = acao => () => {
    acao();
    carrossel.rodar();
  };

  pontos.forEach((ponto, indice) => ponto.addEventListener('click', eRecomecar(() => carrossel.irPara(indice))));
  buscar('.nt-ant').addEventListener('click', eRecomecar(carrossel.voltar));
  buscar('.nt-prox').addEventListener('click', eRecomecar(carrossel.avancar));
  ['pointerdown', 'focusin', 'mouseenter'].forEach(evento => caixa.addEventListener(evento, carrossel.parar));
  ['mouseleave', 'focusout'].forEach(evento => caixa.addEventListener(evento, carrossel.rodar));
  trilho.addEventListener('keydown', evento => {
    if (evento.key === 'ArrowRight') {
      carrossel.avancar();
      evento.preventDefault();
    }
    if (evento.key === 'ArrowLeft') {
      carrossel.voltar();
      evento.preventDefault();
    }
  });
  carrossel.rodar();
}
/* ---------- links de páginas que ainda não existem no protótipo ---------- */
function prepararAvisoDePaginaNaoPrototipada() {
  const aviso = buscar('.aviso');
  let relogio;
  document.addEventListener('click', evento => {
    const link = evento.target.closest('a[href="#nao-prototipada"]');
    if (!link) {
      return;
    }
    evento.preventDefault();
    aviso.hidden = false;
    clearTimeout(relogio);
    relogio = setTimeout(() => { aviso.hidden = true; }, 3200);
  });
}

/* ---------- barra fixa que aparece quando o topo sai da tela ---------- */
function prepararBarraFixa() {
  const barra = buscar('.barra-fixa');
  const topo = buscar('[data-observa]');
  if (!barra || !topo) {
    return;
  }
  new IntersectionObserver(([entrada]) => barra.classList.toggle('on', !entrada.isIntersecting)).observe(topo);
}

/* ---------- entradas suaves e números que contam ---------- */
function prepararAnimacoes() {
  quandoAparecer(buscarTodos('.a,.a-pop,.a-rev'), elemento => elemento.classList.add('vis'), { threshold: 0.15, rootMargin: '0px 0px -6% 0px' });

  const contarAte = (elemento, fim) => {
    if (preferePoucoMovimento()) {
      elemento.textContent = fim;
      return;
    }
    let inicio = 0;
    if (fim > 1000) {
      inicio = fim - 40;
    }
    const comeco = performance.now();
    const passo = agora => {
      const progresso = Math.min(1, (agora - comeco) / 1100);
      elemento.textContent = Math.round(inicio + (fim - inicio) * (1 - Math.pow(1 - progresso, 3)));
      if (progresso < 1) {
        requestAnimationFrame(passo);
      }
    };
    requestAnimationFrame(passo);
  };
  const numerosDoCartao = buscarTodos('[data-n9]').filter(elemento => Number(elemento.dataset.n9) < 1000);
  numerosDoCartao.forEach(elemento => { elemento.textContent = '0'; });
  quandoAparecer(
    [...buscarTodos('[data-num]'), ...numerosDoCartao],
    elemento => contarAte(elemento, Number(elemento.dataset.num ?? elemento.dataset.n9)),
    { threshold: 0.6 });
}

/* ---------- título do topo entra palavra por palavra ---------- */
function prepararTituloPorPalavras() {
  if (preferePoucoMovimento()) {
    return;
  }
  buscarTodos('.heroi h1').forEach(titulo => {
    titulo.setAttribute('aria-label', titulo.textContent.trim());
    const pedacosDeTexto = [];
    const caminhante = document.createTreeWalker(titulo, NodeFilter.SHOW_TEXT);
    while (caminhante.nextNode()) {
      pedacosDeTexto.push(caminhante.currentNode);
    }
    let posicao = 0;
    pedacosDeTexto.forEach(pedaco => {
      const novo = document.createDocumentFragment();
      pedaco.textContent.split(/(\s+)/).forEach(parte => {
        if (!parte) {
          return;
        }
        if (/^\s+$/.test(parte)) {
          novo.append(parte);
          return;
        }
        novo.append(criarPalavra(parte, posicao));
        posicao += 1;
      });
      pedaco.replaceWith(novo);
    });
    titulo.classList.add('h-split');
  });
}

function criarPalavra(texto, posicao) {
  const caixa = document.createElement('span');
  const palavra = document.createElement('span');
  caixa.className = 'w';
  caixa.setAttribute('aria-hidden', 'true');
  palavra.textContent = texto;
  palavra.style.setProperty('--i', posicao);
  caixa.append(palavra);
  return caixa;
}

/* ---------- cabeçalho ganha sombra quando a página rola ---------- */
function prepararSombraDoCabecalho() {
  const cabecalho = buscar('.cab');
  if (!cabecalho) {
    return;
  }
  const atualizar = () => cabecalho.classList.toggle('rolou', scrollY > 8);
  addEventListener('scroll', atualizar, { passive: true });
  atualizar();
}

/* ---------- listas e grades entram em cascata, um item depois do outro ---------- */
function prepararCascata() {
  const grupos = buscarTodos('.lista,.cards,.modal-grade,.mods,.numeros,.passos,.slides');
  grupos.forEach(grupo => {
    [...grupo.children].forEach((item, posicao) => item.style.setProperty('--k', Math.min(posicao, 10)));
    grupo.classList.add('cascata');
  });
  if (preferePoucoMovimento() || !('IntersectionObserver' in window)) {
    grupos.forEach(grupo => grupo.classList.add('vis'));
    return;
  }
  quandoAparecer(grupos, grupo => grupo.classList.add('vis'), { rootMargin: '0px 0px -8% 0px' });
}

/* ---------- voltar ao topo, aviso de cookies e VLibras ---------- */
function prepararExtras() {
  const voltar = buscar('[data-topo]');
  if (voltar) {
    voltar.hidden = false;
    const mostrar = () => voltar.classList.toggle('on', scrollY > 900);
    addEventListener('scroll', mostrar, { passive: true });
    mostrar();
    voltar.addEventListener('click', () => scrollTo({ top: 0, behavior: jeitoDeRolar() }));
  }

  const cookies = buscar('[data-cookies]');
  let jaAceitou = false;
  try {
    jaAceitou = localStorage.getItem('cookies-ok') === '1';
  } catch {
    jaAceitou = false;
  }
  if (cookies && !jaAceitou) {
    setTimeout(() => { cookies.hidden = false; }, 1800);
    buscar('[data-cookies-ok]', cookies).addEventListener('click', () => {
      cookies.hidden = true;
      try {
        localStorage.setItem('cookies-ok', '1');
      } catch {
        /* navegador sem armazenamento: o aviso volta na próxima visita */
      }
    });
  }

  const carregarLibras = () => {
    const script = document.createElement('script');
    script.src = 'https://vlibras.gov.br/app/vlibras-plugin.js';
    script.onload = () => new window.VLibras.Widget('https://vlibras.gov.br/app');
    document.body.appendChild(script);
  };
  addEventListener('load', () => setTimeout(carregarLibras, 2500));
}

prepararTituloPorPalavras();
prepararSombraDoCabecalho();
prepararCascata();
prepararMenu();
prepararCatalogo();
prepararFolhaDoCurso();
prepararNoticias();
prepararAvisoDePaginaNaoPrototipada();
prepararBarraFixa();
prepararAnimacoes();
prepararExtras();
