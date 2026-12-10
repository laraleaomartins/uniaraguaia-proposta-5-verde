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
const protegerHtml = texto => String(texto).replace(/[&<>"]/g, letra => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[letra]));

const TEXTOS = lerJson('textos-script');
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

  const linhaDaFicha = (rotulo, valor) => {
    if (!valor) {
      return '';
    }
    return `<li><span>${rotulo}</span><strong>${protegerHtml(valor)}</strong></li>`;
  };

  const emblema = curso => {
    if (!curso.emblema) {
      return '';
    }
    return `<img src="${curso.emblema}" alt="" width="64" height="64">`;
  };

  const apresentacao = curso => {
    if (!curso.apresentacao) {
      return '';
    }
    return `<p class="f-txt">${protegerHtml(curso.apresentacao)}</p>`;
  };

  const professores = curso => {
    if (!curso.professores) {
      return '';
    }
    return `<p class="f-prof">${formatar(TEXTOS.folhaProfessores, curso.professores)}</p>`;
  };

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
  let atual = 0;
  let relogio;

  const marcar = posicao => {
    atual = posicao;
    slides.forEach((slide, indice) => slide.classList.toggle('on', indice === posicao));
    pontos.forEach((ponto, indice) => ponto.toggleAttribute('aria-current', indice === posicao));
  };
  const irPara = posicao => {
    const destino = (posicao + slides.length) % slides.length;
    trilho.scrollTo({ left: destino * trilho.clientWidth, behavior: jeitoDeRolar() });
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
    const posicao = Math.round(trilho.scrollLeft / trilho.clientWidth);
    if (posicao !== atual) {
      marcar(posicao);
    }
  }, { passive: true });
  pontos.forEach((ponto, indice) => ponto.addEventListener('click', () => { irPara(indice); rodar(); }));
  buscar('.nt-ant').addEventListener('click', () => { irPara(atual - 1); rodar(); });
  buscar('.nt-prox').addEventListener('click', () => { irPara(atual + 1); rodar(); });
  ['pointerdown', 'focusin', 'mouseenter'].forEach(evento => caixa.addEventListener(evento, parar));
  ['mouseleave', 'focusout'].forEach(evento => caixa.addEventListener(evento, rodar));
  trilho.addEventListener('keydown', evento => {
    if (evento.key === 'ArrowRight') {
      irPara(atual + 1);
      evento.preventDefault();
    }
    if (evento.key === 'ArrowLeft') {
      irPara(atual - 1);
      evento.preventDefault();
    }
  });
  marcar(0);
  rodar();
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
  const aoAparecer = new IntersectionObserver(entradas => entradas.forEach(entrada => {
    if (entrada.isIntersecting) {
      entrada.target.classList.add('vis');
      aoAparecer.unobserve(entrada.target);
    }
  }), { threshold: 0.15, rootMargin: '0px 0px -6% 0px' });
  buscarTodos('.a,.a-pop,.a-rev').forEach(elemento => aoAparecer.observe(elemento));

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
  const contador = new IntersectionObserver(entradas => entradas.forEach(entrada => {
    if (!entrada.isIntersecting) {
      return;
    }
    contador.unobserve(entrada.target);
    const valor = entrada.target.dataset.num ?? entrada.target.dataset.n9;
    contarAte(entrada.target, Number(valor));
  }), { threshold: 0.6 });
  buscarTodos('[data-num]').forEach(elemento => contador.observe(elemento));
  buscarTodos('[data-n9]').forEach(elemento => {
    if (Number(elemento.dataset.n9) < 1000) {
      elemento.textContent = '0';
      contador.observe(elemento);
    }
  });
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
  const aoAparecer = new IntersectionObserver(entradas => entradas.forEach(entrada => {
    if (entrada.isIntersecting) {
      entrada.target.classList.add('vis');
      aoAparecer.unobserve(entrada.target);
    }
  }), { rootMargin: '0px 0px -8% 0px' });
  grupos.forEach(grupo => aoAparecer.observe(grupo));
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
