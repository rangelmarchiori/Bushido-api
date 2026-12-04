(() => {
"use strict";

const S = { swagger: null, cache: {}, editando: null };
const $ = (s, r = document) => r.querySelector(s);
const $$ = (s, r = document) => [...r.querySelectorAll(s)];



  const RE_DATA = /^\d{4}-\d{2}-\d{2}$/;
  const RE_HORA = /^\d{2}:\d{2}(:\d{2}(\.\d+)?)?$/;

  function fmt(v) {
    if (v === null || v === undefined || v === "") return "—";
    if (Array.isArray(v)) return `[${v.length}]`;
    if (typeof v === "object") return "(…)";
    if (typeof v === "boolean") return v ? "sim" : "não";
    if (typeof v === "string") {
      if (RE_DATA.test(v)) {
	const [a, m, d] = v.split("-");
	return `${d}/${m}/${a}`;
      }
      if (RE_HORA.test(v)) return v.slice(0, 5);
      if (/^\d{4}-\d{2}-\d{2}T/.test(v))
	return new Date(v).toLocaleString("pt-BR", { dateStyle: "short", timeStyle: "short" });
    }
    return String(v);
  }


  function toast(msg, tipo = "ok", ms = 4200) {
    const box = $("#toasts");
  if (!box) return;
  const d = document.createElement("div");
  d.className = "toast " + tipo;
  d.textContent = msg;
  box.appendChild(d);
  setTimeout(() => { d.style.opacity = "0"; d.style.transition = ".3s"; }, ms);
  setTimeout(() => d.remove(), ms + 320);
}

async function http(url, { method = "GET", body } = {}) {
  if (/\/\/|NaN|undefined/.test(url))
    throw new Error("Requisição inválida: " + url + " — selecione os campos antes de enviar.");
  const res = await fetch((window.API_BASE || "") + url, {
    method,
    headers: { "Content-Type": "application/json", Accept: "application/json" },
    body: body ? JSON.stringify(body) : undefined
  });
  const txt = await res.text();
  if (!res.ok) {
    let d = txt;
    try {
      const j = JSON.parse(txt);
      if (j.errors && typeof j.errors === "object") {
        d = Object.entries(j.errors)
          .flatMap(([campo, msgs]) => [].concat(msgs).map(m => `${campo}: ${m}`))
          .join(" · ");
      } else {
        d = j.detail || j.title || j.message || j.mensagem || j.erro || txt;
      }
    } catch {}
    throw new Error(String(d || res.status).slice(0, 400));
  }
  if (!txt) return null;
  try { return JSON.parse(txt); } catch { return txt; }
}

const esc = s => s.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");



async function swagger() {
  if (S.swagger) return S.swagger;
  for (const u of ["/swagger/v1/swagger.json", "/openapi/v1.json"]) {
    try { const s = await http(u); if (s && s.paths) { S.swagger = s; return s; } } catch {}
  }
  return null;
}

const item = p => S.swagger.paths[p];

function achar(re, m) {
  return Object.keys(S.swagger.paths).find(p => re.test(p) && (!m || item(p)[m]));
}

function schemaDe(p, m) {
  const op = item(p) && item(p)[m];
  let s = op && op.requestBody && op.requestBody.content
    && op.requestBody.content["application/json"]
    && op.requestBody.content["application/json"].schema;
  if (s && s.$ref) s = S.swagger.components.schemas[s.$ref.split("/").pop()];
  return s && s.properties ? s : null;
}


function montar(p, vals) {
  const objeto = vals !== null && typeof vals === "object" && !Array.isArray(vals);
  const pos = objeto
    ? [vals.eventoId ?? vals.idEvento ?? vals.id, vals.kohaiId ?? vals.atletaId, vals.categoriaId]
    : (Array.isArray(vals) ? vals : []);
  let n = 0;

  return p.replace(/\{([^}]+)\}/g, (_, nome) => {
    if (objeto) {
      const k = Object.keys(vals).find(c => c.toLowerCase() === nome.toLowerCase());
      if (k && vals[k] !== undefined && vals[k] !== null && vals[k] !== "") return vals[k];
    }
    const v = pos[n++];
    return (v === undefined || v === null || Number.isNaN(v)) ? "" : v;
  });
}

const LABEL = {
  nome: "Nome", dataNascimento: "Data de nascimento", faixa: "Faixa", sexoId: "Sexo",
  sexoBiologico: "Sexo", sexo: "Sexo", cpf: "CPF", email: "E-mail", numero: "Telefone",
  dojo: "Dojo", peso: "Peso (kg)", altura: "Altura (m)", categoriaId: "Categoria",
  idade: "Idade", pesoMin: "Peso mínimo", pesoMax: "Peso máximo",
  dataInicio: "Data de início", dataTermino: "Data de término",
  horaInicioPrevisto: "Hora de início", horaFimPrevisto: "Hora de fim",
  tipo: "Tipo", convidados: "Convidados", valor: "Valor", status: "Ativo",
  identificacao: "Identificação", totalKohais: "Total de atletas"
};

const FAIXAS = ["Branca", "Cinza", "Amarela", "Laranja", "Verde", "Roxa", "Marrom", "Preta"];

/* TimeOnly/TimeSpan: o .NET exige "HH:mm:ss"; o <input type=time> pode dar "08:00" */
function normalizarHora(v) {
  if (v === undefined || v === null || v === "") return "";
  const s = String(v).trim();
  const m = s.match(/^(\d{1,2}):(\d{2})(?::(\d{2}))?/);
  if (m) return `${m[1].padStart(2, "0")}:${m[2]}:${(m[3] || "00").padStart(2, "0")}`;
  if (/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}/.test(s)) return s.slice(11, 19);
  return s;
}

function selectHTML(opcoes, valor, tipo) {
  const v = valor === undefined || valor === null ? "" : String(valor);
  return `<select data-t="${tipo || "string"}"><option value="">—</option>${
    opcoes.map(o => `<option value="${o.v}"${String(o.v) === v ? " selected" : ""}>${o.t}</option>`)
      .join("")}</select>`;
}

function inputDe(nome, c, valor) {
  const v = valor === undefined || valor === null ? "" : valor;
  const type = c.type, format = c.format, op = c.enum;

  if (op) return selectHTML(op.map(x => ({ v: x, t: x })), v, type);
  if (nome === "faixa") return selectHTML(FAIXAS.map(x => ({ v: x, t: x })), v);

  if (/^sexo/i.test(nome)) {
    if (type === "integer" || type === "number") {
      const src = (S.cache.sexos || []).map(s => ({ v: s.id, t: s.nome }));
      return selectHTML(src.length ? src : [{ v: 1, t: "Masculino" }, { v: 2, t: "Feminino" }], v, "integer");
    }
    return selectHTML([{ v: "Masculino", t: "Masculino" }, { v: "Feminino", t: "Feminino" }], v);
  }

  if (nome === "categoriaId" && (S.cache.categorias || []).length)
    return selectHTML(S.cache.categorias.map(c2 => ({ v: c2.id, t: c2.nome })), v, "integer");

  if (type === "boolean") return `<input data-t="boolean" type="checkbox"${v ? " checked" : ""}>`;

  if (type === "integer" || type === "number")
    return `<input data-t="${type}" type="number" step="${type === "integer" ? "1" : "0.01"}" value="${v}">`;

  if (format === "date" || /date$/.test(format || ""))
    return `<input data-t="date" type="date" value="${String(v).slice(0, 10)}">`;

  if (format === "time" || /time-?span/.test(format || "") || /^hora/i.test(nome))
    return `<input data-t="time" type="time" step="1" value="${normalizarHora(v)}">`;

  const ph = format === "date-time" ? ' placeholder="2027-03-13T08:00:00"' : "";
  return `<input data-t="string" type="text" value="${String(v).replace(/"/g, "&quot;")}"${ph}>`;
}


function valorInicial(obj, campo) {
  if (!obj) return undefined;
  const low = k => k.toLowerCase();
  if (obj[campo] !== undefined && (typeof obj[campo] !== "object" || obj[campo] === null))
    return obj[campo];

  const alvo = low(campo);
  const chaves = Object.keys(obj);
  let k = chaves.find(c => low(c) === alvo);
  if (k && (typeof obj[k] !== "object" || obj[k] === null)) return obj[k];

  const alias = {
    sexobiologico: ["sexo", "sexoid"],
    sexoid: ["sexobiologico", "sexo"],
    categoriaid: ["categoria"]
  }[alvo] || [];

  for (const a of alias) {
    k = chaves.find(c => low(c) === a);
    if (k && (typeof obj[k] !== "object" || obj[k] === null)) return obj[k];
  }
  return undefined;
}

function camposDeSchema(sch, pre, ignorar, valores) {
  ignorar = ignorar || ["id"];
  const ents = Object.entries(sch.properties)
    .filter(([k, p]) => ignorar.indexOf(k) < 0 && !p.$ref && p.type !== "object" && p.type !== "array");
  if (!ents.length) return "";
  return `<div class="campos${ents.length === 1 ? " one" : ""}">` +
    ents.map(([k, p]) => `
      <div class="cp">
        <label>${LABEL[k] || k}</label>
        <span data-nome="${pre}${k}">${inputDe(k, p, valores ? valorInicial(valores, k) : undefined)}</span>
      </div>`).join("") + `</div>`;
}

function lerCampos(cont, pre) {
  const o = {};
  cont.querySelectorAll(`[data-nome^="${pre}"]`).forEach(w => {
    const el = w.querySelector("input,select");
    if (!el) return;
    const n = w.dataset.nome.slice(pre.length);
    const t = el.dataset.t;
    if (t === "boolean") { if (el.checked) o[n] = true; return; }
    if (el.value === "") return;
    if (t === "time") { o[n] = normalizarHora(el.value); return; }
    o[n] = t === "integer" ? parseInt(el.value, 10)
       : t === "number" ? parseFloat(el.value)
       : el.value;
  });
  return o;
}

function tabela(arr, acoes) {
  if (!Array.isArray(arr)) return `<pre>${JSON.stringify(arr, null, 2)}</pre>`;
  if (!arr.length) return `<div class="vazio">nenhum registro ainda</div>`;
  const cols = [...new Set(arr.flatMap(o => Object.keys(o)
    .filter(k => o[k] === null || typeof o[k] !== "object")))].slice(0, 6);
  return `<table><thead><tr>${cols.map(c => `<th>${LABEL[c] || c}</th>`).join("")}` +
    `${acoes ? "<th></th>" : ""}</tr></thead><tbody>` +
    arr.map(o => "<tr>" + cols.map(c => `<td>${fmt(o[c])}</td>`).join("") +
      (acoes ? `<td>${acoes(o)}</td>` : "") + "</tr>").join("") +
    "</tbody></table>";
}



async function carregarFontes(lista, force) {
  for (const p of lista) {
    const k = p.replace(/\//g, "");
    if (S.cache[k] && !force) continue;
    try {
      const d = await http(p);
      S.cache[k] = Array.isArray(d) ? d : (d && d.items ? d.items : []);
    } catch { S.cache[k] = []; }
  }
}


function chaveHTML(d) {
  if (!d || !Array.isArray(d.rodadas)) return null;
  return `<div class="bracket">` + d.rodadas.map(r => `
    <div class="col">
      <h4>${r.nome || ("Rodada " + r.rodada)}</h4>
      ${(r.lutas || []).map(l => l.ehBye ? `
        <div class="luta bye">
          <div>${(l.atletaA && l.atletaA !== "—") ? l.atletaA : (l.atletaB || "—")}</div>
          <div class="tag">passou direto</div>
        </div>` : `
        <div class="luta">
          <div class="${l.vencedorLado === "A" ? "w" : ""}">${l.atletaA || "—"}</div>
          <div class="${l.vencedorLado === "B" ? "w" : ""}">${l.atletaB || "—"}</div>
          ${(l.placarA !== null && l.placarA !== undefined) ||
            (l.placarB !== null && l.placarB !== undefined)
            ? `<div class="pl">${l.placarA ?? ""} × ${l.placarB ?? ""}</div>` : ""}
        </div>`).join("")}
    </div>`).join("") + `</div>`;
}


function layout(ativo) {
  const top = $("#top");
  if (!top) return;
  const links = [
    ["/montagem.html", "Evento"],
    ["/atletas.html", "Atletas"],
    ["/categorias.html", "Categorias"],
    ["/eventos.html", "Eventos"]
  ];
  top.innerHTML = `<header><div class="inner">
    <div class="brand"><i class="cruz"></i>Bushido <span>gestão de competições</span></div>
    <nav>${links.map(([h, t]) =>
      `<a href="${h}"${h === ativo ? ' class="on"' : ""}>${t}</a>`).join("")}</nav>
  </div></header>`;
}

function offline() {
  return `<div class="card" style="max-width:520px;margin:2rem auto">
    <div class="ct">Servidor indisponível</div>
    <div class="cd">Verifique se a aplicação está em execução.</div></div>`;
}



async function crud(cfg) {
  const main = $("#conteudo");
  if (!(await swagger())) { main.innerHTML = offline(); return; }

  const um = new RegExp("^" + esc(cfg.endpoint) + "/\\{[^}]+\\}$");
  const pGetUm = achar(um, "get");
  const pPut   = achar(um, "put");
  const pDel   = achar(um, "delete");

  main.innerHTML = `
    <div class="intro"><h1>${cfg.titulo}</h1><p>${cfg.desc}</p></div>
    <div class="cols">
      <div class="card">
        <div class="ch"><div class="ct" id="form-titulo">Novo ${cfg.singular.toLowerCase()}</div>
          <span class="selo" id="selo-edit" hidden>editando</span></div>
        <div class="cd">Preencha e salve. A lista ao lado atualiza na hora.</div>
        <div id="form"></div>
        <div class="row" style="margin:0">
          <button class="pri" id="btn-salvar">salvar ${cfg.singular.toLowerCase()}</button>
          <button class="sec" id="btn-cancelar" hidden>cancelar</button>
        </div>
        <div class="out" id="out-form"></div>
      </div>
      <div class="card">
        <div class="ch"><div class="ct">${cfg.titulo} cadastrados</div>
          <button class="sec" id="btn-recarregar">↻ atualizar</button></div>
        <div class="cd" id="contagem">&nbsp;</div>
        <div class="out" id="out-lista" style="max-height:600px"></div>
      </div>
    </div>`;

  if (cfg.fontes) await carregarFontes(cfg.fontes);

  const schPost = schemaDe(cfg.endpoint, "post");
  const schPut  = pPut ? schemaDe(pPut, "put") : null;

  function montarForm(valores) {
    const sch = S.editando ? (schPut || schPost) : schPost;
    $("#form").innerHTML = sch ? camposDeSchema(sch, "f_", ["id"], valores)
      : `<div class="vazio">formulário indisponível</div>`;
  }

  function modoNovo() {
    S.editando = null;
    $("#form-titulo").textContent = `Novo ${cfg.singular.toLowerCase()}`;
    $("#selo-edit").hidden = true;
    $("#btn-cancelar").hidden = true;
    $("#btn-salvar").textContent = `salvar ${cfg.singular.toLowerCase()}`;
    montarForm();
    $("#out-form").innerHTML = "";
  }

  async function modoEdicao(id) {
    try {
      const dados = await http(montar(pGetUm, [id]));
      S.editando = id;
      $("#form-titulo").textContent = `Editar ${cfg.singular.toLowerCase()} #${id}`;
      $("#selo-edit").hidden = false;
      $("#btn-cancelar").hidden = false;
      $("#btn-salvar").textContent = "salvar alterações";
      montarForm(dados);
      $("#out-form").innerHTML = "";
      window.scrollTo({ top: 0, behavior: "smooth" });
    } catch (e) { toast(e.message, "err", 9000); }
  }

  async function carregar() {
    try {
      const d = await http(cfg.endpoint);
      const arr = Array.isArray(d) ? d : (d && d.items ? d.items : []);
      $("#contagem").textContent = `${arr.length} registro(s)`;
      $("#out-lista").innerHTML = tabela(arr, o =>
        `<span style="display:inline-flex;gap:.3rem">
           ${pGetUm && pPut ? `<button class="edit" data-edit="${o.id}">editar</button>` : ""}
           ${pDel ? `<button class="del" data-del="${o.id}">excluir</button>` : ""}
         </span>`);

      $$("#out-lista [data-edit]").forEach(b =>
        b.onclick = () => modoEdicao(b.dataset.edit));

      $$("#out-lista [data-del]").forEach(b => {
        b.onclick = async () => {
          if (!confirm(`Excluir o registro #${b.dataset.del}?`)) return;
          try {
            await http(montar(pDel, [b.dataset.del]), { method: "DELETE" });
            toast("excluído", "ok", 2000);
            if (String(S.editando) === b.dataset.del) modoNovo();
            carregar();
          } catch (e) { toast(e.message, "err", 9000); }
        };
      });
    } catch (e) {
      $("#out-lista").innerHTML = `<div class="erro">${e.message}</div>`;
    }
  }

  $("#btn-recarregar").onclick = carregar;
  $("#btn-cancelar").onclick = modoNovo;

  $("#btn-salvar").onclick = async () => {
    const btn = $("#btn-salvar");
    btn.disabled = true;
    try {
      const body = lerCampos($("#form"), "f_");
      if (S.editando) {
        if (!pPut) throw new Error("Esta entidade não permite edição.");
        await http(montar(pPut, [S.editando]), { method: "PUT", body });
        toast(`${cfg.singular} atualizado(a)`, "ok");
      } else {
        await http(cfg.endpoint, { method: "POST", body });
        toast(`${cfg.singular} cadastrado(a)`, "ok");
      }
      modoNovo();
      if (cfg.fontes) await carregarFontes(cfg.fontes, true);
      carregar();
    } catch (e) {
      $("#out-form").innerHTML = `<div class="erro">${e.message}</div>`;
      toast(e.message, "err", 9000);
    } finally { btn.disabled = false; }
  };

  modoNovo();
  carregar();
}



async function montagem() {
  const main = $("#conteudo");
  if (!(await swagger())) { main.innerHTML = offline(); return; }

  await carregarFontes(["/eventos", "/categorias", "/kohais"], true);
  const eventos = S.cache.eventos || [];

  if (!eventos.length) {
    main.innerHTML = `<div class="card" style="max-width:520px;margin:2rem auto">
      <div class="ct">Nenhum evento cadastrado</div>
      <div class="cd">Cadastre um evento antes de montar as chaves.</div>
      <p><a class="pri" href="/eventos.html">ir para eventos</a></p></div>`;
    return;
  }

  main.innerHTML = `
    <div class="intro"><h1>Evento em andamento</h1>
      <p>Vincule categorias, inscreva atletas e gere as chaves. Cada lista tem seu botão de cancelar.</p></div>

    <div class="card" style="margin-bottom:.9rem">
      <div class="ch"><div class="ct">Evento</div></div>
      <select id="ev" class="evsel">${eventos.map(e =>
        `<option value="${e.id}">${e.nome}</option>`).join("")}</select>
    </div>

    <div class="grid" id="passos">
      <div class="card">
        <div class="ch"><div class="ct">1 · Categorias no evento</div>
          <span class="pill" id="n-cat">0</span></div>
        <div class="cd">A categoria precisa estar no evento para receber atletas.</div>
        <div class="row">
          <div class="cp"><label>Categoria</label><select id="sel-cat"></select></div>
          <button class="pri" id="btn-cat">vincular</button>
        </div>
        <div class="out" id="out-cat"></div>
      </div>

      <div class="card">
        <div class="ch"><div class="ct">2 · Atletas no evento</div>
          <span class="pill" id="n-atl">0</span></div>
        <div class="cd">Inscreve o competidor no evento. "cancelar" remove do evento.</div>
        <div class="row">
          <div class="cp"><label>Atleta</label><select id="sel-atl"></select></div>
          <button class="pri" id="btn-atl">inscrever</button>
        </div>
        <div class="out" id="out-atl"></div>
      </div>

      <div class="card">
        <div class="ch"><div class="ct">3 · Atleta na categoria</div></div>
        <div class="cd">Coloca o atleta na chave da categoria.</div>
        <div class="row">
          <div class="cp"><label>Atleta</label><select id="sel-atl2"></select></div>
          <div class="cp"><label>Categoria</label><select id="sel-cat2"></select></div>
          <button class="pri" id="btn-insc">inscrever</button>
          <button class="del" id="btn-cancelar-insc" style="padding:.5rem .7rem">cancelar</button>
        </div>
        <div class="out" id="out-insc"></div>
      </div>
    </div>

    <div class="intro" style="margin-top:1.6rem"><h1>Chaves</h1>
      <p>Clique em kumite ou kata. Para refazer, exclua a chave e gere de novo.</p></div>
    <div class="grid" id="chaves"></div>`;

  const ev = () => parseInt($("#ev").value, 10);

  const paths = {
    cats:      achar(/^\/eventos\/\{[^}]+\}\/categorias$/, "get"),
    catsPost:  achar(/^\/eventos\/\{[^}]+\}\/categorias\/\{[^}]+\}$/, "post"),
    catsDel:   achar(/^\/eventos\/\{[^}]+\}\/categorias\/\{[^}]+\}$/, "delete"),
    atls:      achar(/^\/eventos\/\{[^}]+\}\/kohais$/, "get"),
    atlsPost:  achar(/^\/eventos\/\{[^}]+\}\/kohais\/\{[^}]+\}$/, "post"),
    atlsDel:   achar(/^\/eventos\/\{[^}]+\}\/kohais\/\{[^}]+\}$/, "delete"),
    inscGet:   achar(/^\/eventos\/\{[^}]+\}\/kohais\/\{[^}]+\}\/categorias$/, "get"),
    inscPost:  achar(/^\/eventos\/\{[^}]+\}\/kohais\/\{[^}]+\}\/categorias\/\{[^}]+\}$/, "post"),
    inscDel:   achar(/^\/eventos\/\{[^}]+\}\/kohais\/\{[^}]+\}\/categorias\/\{[^}]+\}$/, "delete")
  };

  const pKumite    = achar(/kumite/i, "post");
  const pKata      = achar(/kata/i, "post");
  const pKumiteDel = achar(/kumite/i, "delete");
  const pKataDel   = achar(/kata/i, "delete");

  let atletasEvento = [];
  let categoriasEvento = [];
  let inscricoes = [];

  const soIds = arr => [...new Set(arr.filter(v => v !== undefined && v !== null && v !== ""))];


  function candsCategoria(obj) {
    const nome = obj.nome || obj.categoria || obj.categoriaNome;
    const daCache = (S.cache.categorias || []).find(x =>
      String(x.nome || "").toLowerCase() === String(nome || "").toLowerCase());
    return soIds([
      obj.categoriaId,
      daCache ? daCache.id : undefined,
      obj.categoriaEventoId,
      obj.id
    ]);
  }

  function candsAtleta(obj) {
    return soIds([obj.kohaiId, obj.idKohai, obj.kohai && obj.kohai.id, obj.id]);
  }


  async function verChave(btn, apagar) {
    const card = btn.closest(".card");
    const box = card.querySelector(".out");
    const id = parseInt(btn.dataset.ev, 10);
    const cat = parseInt(btn.dataset.cat, 10);
    const tipo = btn.dataset.tipo;
    const p = btn.dataset.chave;
    const url = montar(p, { eventoId: id, categoriaId: cat });

    if (apagar) {
      const pDel = tipo === "kata" ? pKataDel : pKumiteDel;
      if (!pDel) { toast("O servidor não oferece exclusão de chave.", "err", 9000); return; }
      if (!confirm(`Excluir a chave de ${tipo} desta categoria?`)) return;
      try {
        await http(montar(pDel, { eventoId: id, categoriaId: cat }), { method: "DELETE" });
        toast(`Chave de ${tipo} excluída`, "ok");
        box.innerHTML = `<div class="vazio">chave excluída — clique em ${tipo} para gerar outra</div>`;
      } catch (e) { toast(e.message, "err", 9000); }
      return;
    }

    box.innerHTML = `<div class="vazio">carregando…</div>`;

    let d = null;
    try { d = await http(url); } catch (e) { /* ainda não existe */ }

    if (!d) {
      try {
        await http(url, { method: "POST" });
        d = await http(url);
        toast(`Chave de ${tipo} gerada`, "ok");
      } catch (e) {
        box.innerHTML = `<div class="erro">${e.message}</div>`;
        toast(e.message, "err", 9000);
        return;
      }
    }

    const pDel = tipo === "kata" ? pKataDel : pKumiteDel;
    box.innerHTML = (chaveHTML(d) || tabela(d)) +
      (pDel ? `<div class="row" style="margin-top:.5rem">
        <button class="del" data-delchave="1" data-chave="${p}" data-ev="${id}"
                data-cat="${cat}" data-tipo="${tipo}">excluir chave</button>
      </div>` : "");
  }


  async function cancelarInscricao(kohaiIds, catIds, nomeCat) {
    if (!paths.inscDel) {
      toast("O servidor não oferece cancelamento de inscrição na categoria.", "err", 9000);
      return;
    }
    const ks = soIds([].concat(kohaiIds));
    const cs = soIds([].concat(catIds));
    if (!ks.length || !cs.length) { toast("Selecione atleta e categoria.", "err"); return; }
    console.debug("[bushido] cancelar inscrição", { ks, cs, nomeCat });
    if (!confirm(`Cancelar a inscrição${nomeCat ? ` em "${nomeCat}"` : ""}?`)) return;

    let ultimo = null;
    for (const kohaiId of ks) {
      for (const categoriaId of cs) {
        try {
          await http(montar(paths.inscDel, { eventoId: ev(), kohaiId, categoriaId }),
            { method: "DELETE" });
          toast("Inscrição cancelada", "ok");
          recarregar();
          return;
        } catch (e) { ultimo = e; }
      }
    }
    toast(ultimo ? ultimo.message : "Não foi possível cancelar.", "err", 9000);
  }

  async function cancelarNoEvento(obj) {
    if (!paths.atlsDel) {
      toast("O servidor não oferece remoção de atleta do evento.", "err", 9000);
      return;
    }
    const ks = candsAtleta(obj);
    if (!ks.length) { toast("Atleta sem identificador.", "err"); return; }
    console.debug("[bushido] remover do evento", ks);
    if (!confirm("Cancelar a inscrição deste atleta no evento? As inscrições em categorias também saem.")) return;

    let ultimo = null;
    for (const kohaiId of ks) {
      try {
        await http(montar(paths.atlsDel, { eventoId: ev(), kohaiId }), { method: "DELETE" });
        toast("Atleta removido do evento", "ok");
        recarregar();
        return;
      } catch (e) { ultimo = e; }
    }
    toast(ultimo ? ultimo.message : "Não foi possível remover.", "err", 9000);
  }

  async function desvincularCategoria(obj) {
    if (!paths.catsDel) { toast("O servidor não oferece desvincular categoria.", "err", 9000); return; }
    const cs = candsCategoria(obj);
    if (!cs.length) { toast("Categoria sem identificador.", "err"); return; }
    console.debug("[bushido] desvincular", cs);
    if (!confirm(`Desvincular "${obj.nome || "categoria"}" do evento?`)) return;

    let ultimo = null;
    for (const categoriaId of cs) {
      try {
        await http(montar(paths.catsDel, { eventoId: ev(), categoriaId }), { method: "DELETE" });
        toast("Categoria desvinculada", "ok");
        recarregar();
        return;
      } catch (e) { ultimo = e; }
    }
    toast(ultimo ? ultimo.message : "Não foi possível desvincular.", "err", 9000);
  }


  async function carregarInscricoes(id, atletas) {
    if (!paths.inscGet) return null;
    const linhas = [];
    await Promise.all(atletas.map(async a => {
      const kids = candsAtleta(a);
      if (!kids.length) return;
      try {
        const d = await http(montar(paths.inscGet, { eventoId: id, kohaiId: kids[0] }));
        const arr = Array.isArray(d) ? d : (d && d.items ? d.items : []);
        arr.forEach(c => linhas.push({
          atleta: a.nome || a.kohaiNome || `#${kids[0]}`,
          kohaiIds: kids,
          categoria: c.nome || c.categoria || c.categoriaNome || `#${c.id}`,
          catIds: candsCategoria(c)
        }));
      } catch { /* atleta sem inscrição */ }
    }));
    return linhas;
  }


  async function recarregar() {
    const id = ev();
    const cats = S.cache.categorias || [];
    const atls = S.cache.kohais || [];

    const optsC = cats.map(c => `<option value="${c.id}">${c.nome}</option>`).join("");
    const optsA = atls.map(k => `<option value="${k.id}">${k.nome}</option>`).join("");
    $("#sel-cat").innerHTML  = optsC;
    $("#sel-cat2").innerHTML = optsC;
    $("#sel-atl").innerHTML  = optsA;
    $("#sel-atl2").innerHTML = optsA;

    categoriasEvento = [];

    if (paths.cats) {
      try {
        const d = await http(montar(paths.cats, { eventoId: id }));
        categoriasEvento = Array.isArray(d) ? d : [];
        $("#n-cat").textContent = categoriasEvento.length;
        $("#out-cat").innerHTML = categoriasEvento.length
          ? `<table><thead><tr><th>Categoria</th><th></th></tr></thead><tbody>${
              categoriasEvento.map((c, i) => `<tr><td>${c.nome}</td><td>${
                paths.catsDel
                  ? `<button class="del" data-catdel="${i}">desvincular</button>`
                  : ""}</td></tr>`).join("")}</tbody></table>`
          : `<div class="vazio">nenhuma categoria vinculada</div>`;
      } catch (e) { $("#out-cat").innerHTML = `<div class="erro">${e.message}</div>`; }
    }

    if (paths.atls) {
      try {
        const d = await http(montar(paths.atls, { eventoId: id }));
        atletasEvento = Array.isArray(d) ? d : [];
        $("#n-atl").textContent = atletasEvento.length;
        $("#out-atl").innerHTML = tabela(atletasEvento, (o) => {
          const i = atletasEvento.indexOf(o);
          return paths.atlsDel
            ? `<button class="del" data-atldel="${i}">cancelar</button>`
            : "";
        });
      } catch (e) { $("#out-atl").innerHTML = `<div class="erro">${e.message}</div>`; }
    }

    const box3 = $("#out-insc");
    if (paths.inscGet && atletasEvento.length) {
      inscricoes = (await carregarInscricoes(id, atletasEvento)) || [];
      box3.innerHTML = inscricoes.length
        ? `<table><thead><tr><th>Atleta</th><th>Categoria</th><th></th></tr></thead><tbody>${
            inscricoes.map((l, i) => `<tr><td>${l.atleta}</td><td>${l.categoria}</td><td>${
              paths.inscDel
                ? `<button class="del" data-inscdel="${i}">cancelar</button>`
                : ""}</td></tr>`).join("")}</tbody></table>`
        : `<div class="vazio">nenhum atleta inscrito em categoria</div>`;
    } else {
      box3.innerHTML = `<div class="vazio">use os selects acima e clique em "cancelar"</div>`;
    }

    const box = $("#chaves");
    if (!categoriasEvento.length) {
      box.innerHTML = `<div class="card"><div class="vazio">Vincule categorias ao evento primeiro.</div></div>`;
      return;
    }

    box.innerHTML = categoriasEvento.map(c => `
      <div class="card">
        <div class="ch"><div class="ct">${c.nome}</div>
          <span class="pill v">${c.idade} anos</span></div>
        <div class="cd">${c.faixa} · ${c.pesoMin}–${c.pesoMax} kg</div>
        <div class="row">
          ${pKumite ? `<button class="black" data-chave="${pKumite}" data-ev="${id}" data-cat="${c.id}" data-tipo="kumite"> kumite</button>` : ""}
          ${pKata ? `<button class="black" data-chave="${pKata}" data-ev="${id}" data-cat="${c.id}" data-tipo="kata"> kata</button>` : ""}
          ${pKumiteDel ? `<button class="del" data-chave="${pKumite}" data-ev="${id}" data-cat="${c.id}" data-tipo="kumite" data-apagar="1">excluir kumite</button>` : ""}
          ${pKataDel ? `<button class="del" data-chave="${pKata}" data-ev="${id}" data-cat="${c.id}" data-tipo="kata" data-apagar="1">excluir kata</button>` : ""}
        </div>
        <div class="out"></div>
      </div>`).join("");
  }



  $("#conteudo").addEventListener("click", e => {
    const ch = e.target.closest("[data-chave]");
    if (ch) { verChave(ch, !!ch.dataset.apagar); return; }

    const cd = e.target.closest("[data-catdel]");
    if (cd) { desvincularCategoria(categoriasEvento[+cd.dataset.catdel]); return; }

    const ad = e.target.closest("[data-atldel]");
    if (ad) { cancelarNoEvento(atletasEvento[+ad.dataset.atldel]); return; }

    const idl = e.target.closest("[data-inscdel]");
    if (idl) {
      const l = inscricoes[+idl.dataset.inscdel];
      if (l) cancelarInscricao(l.kohaiIds, l.catIds, l.categoria);
      return;
    }
  });

  function exigir(sel, rotulo) {
    const el = $(sel);
    const v = el ? parseInt(el.value, 10) : NaN;
    if (Number.isNaN(v)) { toast(`Escolha ${rotulo}.`, "err"); return null; }
    return v;
  }

  $("#btn-cat").onclick = async () => {
    const eventoId = exigir("#ev", "o evento");
    const categoriaId = exigir("#sel-cat", "a categoria");
    if (eventoId === null || categoriaId === null) return;
    try {
      await http(montar(paths.catsPost, { eventoId, categoriaId }), { method: "POST" });
      toast("Categoria vinculada ao evento", "ok", 2500);
      recarregar();
    } catch (e) { toast(e.message, "err", 9000); }
  };

  $("#btn-atl").onclick = async () => {
    const eventoId = exigir("#ev", "o evento");
    const kohaiId = exigir("#sel-atl", "o atleta");
    if (eventoId === null || kohaiId === null) return;
    try {
      await http(montar(paths.atlsPost, { eventoId, kohaiId }), { method: "POST" });
      toast("Atleta inscrito no evento", "ok", 2500);
      recarregar();
    } catch (e) { toast(e.message, "err", 9000); }
  };

  $("#btn-insc").onclick = async () => {
    const eventoId = exigir("#ev", "o evento");
    const kohaiId = exigir("#sel-atl2", "o atleta");
    const categoriaId = exigir("#sel-cat2", "a categoria");
    if (eventoId === null || kohaiId === null || categoriaId === null) return;
    try {
      await http(montar(paths.inscPost, { eventoId, kohaiId, categoriaId }), { method: "POST" });
      toast("Atleta inscrito na categoria", "ok", 2500);
      recarregar();
    } catch (e) { toast(e.message, "err", 9000); }
  };

  $("#btn-cancelar-insc").onclick = () => {
    const kohaiId = exigir("#sel-atl2", "o atleta");
    const categoriaId = exigir("#sel-cat2", "a categoria");
    if (kohaiId === null || categoriaId === null) return;
    cancelarInscricao([kohaiId], [categoriaId]);
  };

  $("#ev").onchange = recarregar;
  recarregar();
}


window.Bushido = { crud, montagem };

const page = document.body.dataset.page;
if (page) layout("/" + page + ".html");

})();
