/* Interações das páginas do site da UniAraguaia (a inicial e as internas).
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
/* ---------- carrossel "Viva a UniAraguaia": um cartão no centro e os vizinhos nas laterais ---------- */
function prepararDestaques() {
  buscarTodos('.slides').forEach(caixa => {
    const cartoes = buscarTodos('.slide', caixa);
    const pontos = buscarTodos('.slides-pontos button', caixa);
    if (!cartoes.length) {
      return;
    }
    const total = cartoes.length;
    const ordemDoTab = { true: 0, false: -1 };
    let atual = 0;
    let relogio = null;
    const lugarDo = indice => {
      const distancia = (indice - atual + total) % total;
      if (distancia === 0) {
        return 'centro';
      }
      if (distancia === 1) {
        return 'direita';
      }
      if (distancia === total - 1) {
        return 'esquerda';
      }
      return 'fora';
    };
    const irPara = posicao => {
      atual = (posicao + total) % total;
      cartoes.forEach((cartao, indice) => {
        const lugar = lugarDo(indice);
        const noCentro = lugar === 'centro';
        cartao.dataset.lugar = lugar;
        cartao.setAttribute('aria-hidden', String(!noCentro));
        buscarTodos('a', cartao).forEach(link => link.tabIndex = ordemDoTab[noCentro]);
      });
      pontos.forEach((ponto, indice) => ponto.setAttribute('aria-current', String(indice === atual)));
    };
    const parar = () => clearInterval(relogio);
    const rodar = () => {
      parar();
      if (!preferePoucoMovimento()) {
        relogio = setInterval(() => irPara(atual + 1), 6000);
      }
    };
    const eParar = acao => () => {
      acao();
      parar();
    };

    caixa.classList.add('palco');
    pontos.forEach((ponto, indice) => ponto.addEventListener('click', eParar(() => irPara(indice))));
    const passo = { '1': 1, '-1': -1 };
    buscarTodos('.slides-seta', caixa).forEach(seta => seta.addEventListener('click', eParar(() => irPara(atual + passo[seta.dataset.dir]))));
    cartoes.forEach((cartao, indice) => cartao.addEventListener('click', evento => {
      if (cartao.dataset.lugar !== 'centro') {
        evento.preventDefault();
        irPara(indice);
        parar();
      }
    }));
    let inicioDoToque = null;
    caixa.addEventListener('pointerdown', evento => { inicioDoToque = evento.clientX; parar(); });
    caixa.addEventListener('pointerup', evento => {
      if (inicioDoToque === null) {
        return;
      }
      const arraste = evento.clientX - inicioDoToque;
      inicioDoToque = null;
      if (Math.abs(arraste) > 40) {
        irPara(atual - Math.sign(arraste));
      }
    });
    caixa.addEventListener('keydown', evento => {
      if (evento.key === 'ArrowRight') {
        irPara(atual + 1);
        parar();
      }
      if (evento.key === 'ArrowLeft') {
        irPara(atual - 1);
        parar();
      }
    });
    caixa.addEventListener('focusin', parar);
    irPara(0);
    rodar();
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
  buscarTodos('.heroi h1,.pi-heroi h1').forEach(titulo => {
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

/* ---------- arte do curso: o desenho se forma uma vez e fica pronto na tela ----------
   O vídeo termina se apagando; por isso ele para um pouco antes do fim, com o desenho completo.
   Quem prefere pouco movimento já vê o desenho pronto, sem animação. */
function prepararArteDoCurso() {
  const SEGUNDOS_ANTES_DO_FIM = 0.9;
  buscarTodos('[data-arte]').forEach(video => {
    const pontoFinal = () => video.duration - SEGUNDOS_ANTES_DO_FIM;
    if (preferePoucoMovimento()) {
      video.pause();
      const mostrarPronto = () => { video.currentTime = pontoFinal(); };
      if (video.readyState >= 1) {
        mostrarPronto();
        return;
      }
      video.addEventListener('loadedmetadata', mostrarPronto, { once: true });
      return;
    }
    video.addEventListener('timeupdate', () => {
      if (video.currentTime >= pontoFinal()) {
        video.pause();
      }
    });
  });
}

/* ---------- cabeçalho ganha sombra quando a página rola ---------- */
function prepararSombraDoCabecalho() {
  const cabecalho = buscar('.cab');
  if (!cabecalho) {
    return;
  }
  /* Encolher o cabeçalho muda a altura da página e o navegador recua a rolagem;
     com um limite só, ele encolhia e crescia sem parar (tremia ao recarregar).
     Dois limites, com folga maior que a diferença de altura, deixam o estado estável. */
  const atualizar = () => {
    if (scrollY > 48) {
      cabecalho.classList.add('rolou');
      return;
    }
    if (scrollY < 8) {
      cabecalho.classList.remove('rolou');
    }
  };
  addEventListener('scroll', atualizar, { passive: true });
  atualizar();
}

/* ---------- listas e grades entram em cascata, um item depois do outro ---------- */
function prepararCascata() {
  // a lista de cursos fica de fora: ao trocar de aba, os cartões entram com o mesmo pulo da proposta 1, sem atraso
  const grupos = buscarTodos('.modal-grade,.mods,.numeros,.passos,.slides');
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
  /* as propostas dividem o mesmo endereço; a chave leva a pasta de cada uma para o aceite não valer nas outras */
  const chaveDosCookies = `cookies-ok ${new URL('.', document.baseURI).pathname}`;
  let jaAceitou = false;
  try {
    jaAceitou = localStorage.getItem(chaveDosCookies) === '1';
  } catch {
    jaAceitou = false;
  }
  if (cookies && !jaAceitou) {
    setTimeout(() => { cookies.hidden = false; }, 1800);
    buscar('[data-cookies-ok]', cookies).addEventListener('click', () => {
      cookies.hidden = true;
      try {
        localStorage.setItem(chaveDosCookies, '1');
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
prepararArteDoCurso();
prepararCascata();
prepararMenu();
prepararCatalogo();
prepararNoticias();
prepararDestaques();
prepararBarraFixa();
prepararAnimacoes();
prepararExtras();
