import { useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import Layout from "../components/Layout";
import { conciliar, getExemplo } from "../services/api";
import { IconUpload, IconFile, IconSwap, IconScale } from "../components/icons";

function Dropzone({ titulo, dica, arquivo, onArquivo }) {
  const inputRef = useRef(null);
  const [drag, setDrag] = useState(false);

  function selecionar(f) {
    if (f) onArquivo(f);
  }

  return (
    <div className="glass" style={{ padding: "1.2rem" }}>
      <div className="kpi-label" style={{ marginBottom: "0.7rem" }}>{titulo}</div>
      {arquivo ? (
        <div className="file-chip">
          <IconFile size={15} />
          <span className="grow" style={{ overflow: "hidden", textOverflow: "ellipsis" }}>{arquivo.name}</span>
          <span className="x" onClick={() => onArquivo(null)} title="Remover">✕</span>
        </div>
      ) : (
        <div
          className={`dropzone ${drag ? "drag" : ""}`}
          onClick={() => inputRef.current?.click()}
          onDragOver={(e) => { e.preventDefault(); setDrag(true); }}
          onDragLeave={() => setDrag(false)}
          onDrop={(e) => { e.preventDefault(); setDrag(false); selecionar(e.dataTransfer.files?.[0]); }}
        >
          <div className="dz-icon" style={{ background: "var(--grad-violet)" }}><IconUpload size={22} /></div>
          <div className="dz-title">Arraste ou clique para enviar</div>
          <div className="dz-hint">{dica}</div>
          <input
            ref={inputRef}
            type="file"
            accept=".csv,.xlsx,.xls,.ofx,.txt"
            style={{ display: "none" }}
            onChange={(e) => selecionar(e.target.files?.[0])}
          />
        </div>
      )}
    </div>
  );
}

export default function Upload() {
  const [arquivoA, setArquivoA] = useState(null);
  const [arquivoB, setArquivoB] = useState(null);
  const [tolerancia, setTolerancia] = useState(2);
  const [carregando, setCarregando] = useState(false);
  const [erro, setErro] = useState("");
  const navigate = useNavigate();

  async function usarExemplo() {
    setErro("");
    try {
      const [a, b] = await Promise.all([getExemplo("a"), getExemplo("b")]);
      setArquivoA(a);
      setArquivoB(b);
    } catch {
      setErro("Não foi possível carregar os exemplos.");
    }
  }

  async function executar() {
    if (!arquivoA || !arquivoB) {
      setErro("Envie os dois arquivos.");
      return;
    }
    setErro("");
    setCarregando(true);
    try {
      const resultado = await conciliar({ arquivoA, arquivoB, toleranciaDias: tolerancia });
      navigate(`/resultado/${resultado.resumo.id}`);
    } catch {
      setErro("Falha ao conciliar. Verifique os arquivos e tente novamente.");
    } finally {
      setCarregando(false);
    }
  }

  return (
    <Layout titulo="Nova conciliação" subtitulo="Suba dois arquivos e cruze os lançamentos automaticamente.">
      <div className="glass panel fade-up" style={{ paddingBottom: "1.4rem" }}>
        <div className="upload-grid">
          <Dropzone titulo="Arquivo A · ex: extrato do banco" dica="CSV, Excel ou OFX" arquivo={arquivoA} onArquivo={setArquivoA} />
          <div className="swap"><IconSwap size={18} /></div>
          <Dropzone titulo="Arquivo B · ex: lançamentos do sistema" dica="CSV, Excel ou OFX" arquivo={arquivoB} onArquivo={setArquivoB} />
        </div>

        <div className="between wrap" style={{ marginTop: "1.4rem" }}>
          <div className="field" style={{ minWidth: 240 }}>
            <label>Tolerância de datas: {tolerancia} {tolerancia === 1 ? "dia" : "dias"}</label>
            <input type="range" min="0" max="10" value={tolerancia} onChange={(e) => setTolerancia(Number(e.target.value))} style={{ width: "100%" }} />
          </div>

          <div className="center wrap" style={{ gap: "0.6rem" }}>
            <button className="chip-btn" onClick={usarExemplo} disabled={carregando}>
              <IconFile size={15} /> Usar exemplo
            </button>
            <button className="btn-grad" onClick={executar} disabled={carregando}>
              <span className="center" style={{ gap: "0.5rem" }}>
                <IconScale size={16} /> {carregando ? "Conciliando..." : "Conciliar agora"}
              </span>
            </button>
          </div>
        </div>

        {erro && (
          <div style={{ color: "var(--neg)", background: "var(--neg-bg)", padding: "0.6rem 0.8rem", borderRadius: "var(--radius-sm)", fontSize: "0.85rem", marginTop: "1rem" }}>
            {erro}
          </div>
        )}
      </div>

      <p className="muted" style={{ fontSize: "0.84rem" }}>
        Dica: clique em <strong>Usar exemplo</strong> para testar na hora com um extrato e um sistema fictícios.
        As colunas (data, valor, descrição, documento) são detectadas automaticamente.
      </p>
    </Layout>
  );
}
