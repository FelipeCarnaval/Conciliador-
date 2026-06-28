import { useEffect, useMemo, useState } from "react";
import { useParams } from "react-router-dom";
import { ResponsiveContainer, PieChart, Pie, Cell, Tooltip } from "recharts";
import Layout from "../components/Layout";
import { getDetalhe, baixarExport } from "../services/api";
import { fmtMoeda } from "../utils/format";
import { IconCheck, IconAlert, IconSwap, IconDownload, IconScale } from "../components/icons";

const STATUS = {
  Conciliado: { label: "Conciliados", classe: "st-conciliado", cor: "#10b981" },
  Divergencia: { label: "Divergências", classe: "st-divergencia", cor: "#d97706" },
  ProvavelMatch: { label: "Prováveis", classe: "st-provavel", cor: "#6366f1" },
  SoEmA: { label: "Só no A", classe: "st-soa", cor: "#22d3ee" },
  SoEmB: { label: "Só no B", classe: "st-sob", cor: "#e11d48" },
};

function Badge({ status }) {
  const s = STATUS[status] ?? { label: status, classe: "" };
  return <span className={`st ${s.classe}`}>{s.label}</span>;
}

export default function Resultado() {
  const { id } = useParams();
  const [dados, setDados] = useState(null);
  const [erro, setErro] = useState("");
  const [aba, setAba] = useState("todos");
  const [exportando, setExportando] = useState(null);

  useEffect(() => {
    getDetalhe(id).then(setDados).catch(() => setErro("Conciliação não encontrada."));
  }, [id]);

  const contagens = useMemo(() => {
    if (!dados) return {};
    const c = {};
    for (const it of dados.itens) c[it.status] = (c[it.status] ?? 0) + 1;
    return c;
  }, [dados]);

  if (erro) return <Layout titulo="Resultado"><div className="glass panel">{erro}</div></Layout>;
  if (!dados) return <Layout titulo="Resultado"><div className="glass panel">Carregando...</div></Layout>;

  const r = dados.resumo;
  const itensFiltrados = aba === "todos" ? dados.itens : dados.itens.filter((i) => i.status === aba);

  const dadosPizza = [
    { nome: "Conciliados", valor: r.qtdConciliados, cor: "#10b981" },
    { nome: "Divergências", valor: r.qtdDivergencias, cor: "#d97706" },
    { nome: "Prováveis", valor: r.qtdProvaveis, cor: "#6366f1" },
    { nome: "Só no A", valor: r.qtdSoEmA, cor: "#22d3ee" },
    { nome: "Só no B", valor: r.qtdSoEmB, cor: "#e11d48" },
  ].filter((d) => d.valor > 0);

  const cards = [
    { rotulo: "Conciliados", valor: r.qtdConciliados, grad: "var(--grad-green)", icone: <IconCheck size={20} /> },
    { rotulo: "Divergências", valor: r.qtdDivergencias, grad: "var(--grad-coral)", icone: <IconAlert size={20} /> },
    { rotulo: "Prováveis", valor: r.qtdProvaveis, grad: "var(--grad-violet)", icone: <IconSwap size={20} /> },
    { rotulo: "% Conciliado", valor: `${r.percentualConciliado}%`, grad: "var(--grad-cyan)", icone: <IconScale size={20} /> },
  ];

  const abas = [
    { id: "todos", label: "Todos", count: dados.itens.length },
    { id: "Conciliado", label: "Conciliados", count: contagens.Conciliado ?? 0 },
    { id: "Divergencia", label: "Divergências", count: contagens.Divergencia ?? 0 },
    { id: "ProvavelMatch", label: "Prováveis", count: contagens.ProvavelMatch ?? 0 },
    { id: "SoEmA", label: "Só no A", count: contagens.SoEmA ?? 0 },
    { id: "SoEmB", label: "Só no B", count: contagens.SoEmB ?? 0 },
  ];

  async function exportar(formato) {
    setExportando(formato);
    try { await baixarExport(id, formato); } finally { setExportando(null); }
  }

  return (
    <Layout titulo="Resultado da conciliação" subtitulo={`${r.nomeArquivoA}  ×  ${r.nomeArquivoB}`}>
      <div className="kpi-grid stagger">
        {cards.map((c) => (
          <div key={c.rotulo} className="kpi-card" style={{ "--card-grad": c.grad }}>
            <div className="kpi-head">
              <div className="kpi-icon">{c.icone}</div>
            </div>
            <div className="kpi-label">{c.rotulo}</div>
            <div className="kpi-value">{c.valor}</div>
          </div>
        ))}
      </div>

      <div className="charts-row" style={{ marginBottom: 24 }}>
        <div className="glass panel fade-up">
          <div className="panel-header">
            <div className="panel-icon" style={{ "--panel-grad": "var(--grad-violet)" }}><IconScale size={17} /></div>
            <div>
              <h5 className="panel-title">Distribuição</h5>
              <p className="panel-subtitle">Valor conciliado: {fmtMoeda(r.valorConciliado)}</p>
            </div>
          </div>
          <div className="center wrap" style={{ gap: "1.5rem" }}>
            <div style={{ flex: "0 0 200px", position: "relative" }}>
              <ResponsiveContainer width="100%" height={200}>
                <PieChart>
                  <Pie data={dadosPizza} dataKey="valor" nameKey="nome" innerRadius={58} outerRadius={86} paddingAngle={3} stroke="none">
                    {dadosPizza.map((d, i) => <Cell key={i} fill={d.cor} />)}
                  </Pie>
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
              <div className="center" style={{ position: "absolute", top: "50%", left: "50%", transform: "translate(-50%,-50%)", flexDirection: "column", gap: 0, pointerEvents: "none" }}>
                <div style={{ fontFamily: "Sora, sans-serif", fontSize: "1.5rem", fontWeight: 800 }}>{r.totalLinhasA}</div>
                <div className="muted" style={{ fontSize: "0.75rem" }}>linhas A</div>
              </div>
            </div>
            <ul className="grow" style={{ listStyle: "none", padding: 0, margin: 0, minWidth: 180 }}>
              {dadosPizza.map((d) => (
                <li key={d.nome} className="between" style={{ padding: "0.35rem 0" }}>
                  <span className="center"><span className="gtooltip-dot" style={{ background: d.cor }} />{d.nome}</span>
                  <strong>{d.valor}</strong>
                </li>
              ))}
            </ul>
          </div>
        </div>

        <div className="glass panel fade-up">
          <div className="panel-header">
            <div className="panel-icon" style={{ "--panel-grad": "var(--grad-cyan)" }}><IconDownload size={17} /></div>
            <div>
              <h5 className="panel-title">Exportar relatório</h5>
              <p className="panel-subtitle">Baixe o resultado completo</p>
            </div>
          </div>
          <div className="center wrap" style={{ gap: "0.6rem" }}>
            <button className="chip-btn" onClick={() => exportar("excel")} disabled={exportando}>
              <IconDownload size={15} /> {exportando === "excel" ? "Gerando..." : "Excel"}
            </button>
            <button className="chip-btn" onClick={() => exportar("pdf")} disabled={exportando}>
              <IconDownload size={15} /> {exportando === "pdf" ? "Gerando..." : "PDF"}
            </button>
          </div>
          <div className="mt-4 muted" style={{ fontSize: "0.84rem" }}>
            <div>Linhas A: <strong>{r.totalLinhasA}</strong> · Linhas B: <strong>{r.totalLinhasB}</strong></div>
            <div className="mt-2">Tolerância usada: <strong>{r.toleranciaDias} dia(s)</strong></div>
          </div>
        </div>
      </div>

      <div className="glass panel fade-up">
        <div className="tabs">
          {abas.map((a) => (
            <button key={a.id} className={`tab ${aba === a.id ? "active" : ""}`} onClick={() => setAba(a.id)}>
              {a.label} <span className="count">{a.count}</span>
            </button>
          ))}
        </div>

        <div style={{ overflowX: "auto" }}>
          <table className="recon-table">
            <thead>
              <tr>
                <th>Status</th><th>Data</th><th>Descrição</th><th>Documento</th>
                <th className="num">Valor A</th><th className="num">Valor B</th><th className="num">Delta</th>
              </tr>
            </thead>
            <tbody>
              {itensFiltrados.map((it, i) => (
                <tr key={i}>
                  <td><Badge status={it.status} /></td>
                  <td>{it.data ?? "—"}</td>
                  <td>{it.descricao || "—"}{it.similaridade != null && <span className="muted" style={{ fontSize: "0.75rem", marginLeft: 6 }}>({it.similaridade}%)</span>}</td>
                  <td>{it.documento ?? "—"}</td>
                  <td className="num">{it.valorA != null ? fmtMoeda(it.valorA) : "—"}</td>
                  <td className="num">{it.valorB != null ? fmtMoeda(it.valorB) : "—"}</td>
                  <td className={`num ${it.delta > 0 ? "delta-pos" : it.delta < 0 ? "delta-neg" : ""}`}>
                    {it.delta ? fmtMoeda(it.delta) : "—"}
                  </td>
                </tr>
              ))}
              {itensFiltrados.length === 0 && (
                <tr><td colSpan={7} className="muted" style={{ textAlign: "center", padding: "1.5rem" }}>Nenhum item nesta categoria.</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </Layout>
  );
}
