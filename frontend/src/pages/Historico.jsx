import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import Layout from "../components/Layout";
import { getHistorico } from "../services/api";
import { fmtMoeda } from "../utils/format";
import { IconHistory } from "../components/icons";

export default function Historico() {
  const [lista, setLista] = useState(null);
  const [erro, setErro] = useState("");
  const navigate = useNavigate();

  useEffect(() => {
    getHistorico().then(setLista).catch(() => setErro("Falha ao carregar o histórico."));
  }, []);

  return (
    <Layout titulo="Histórico" subtitulo="Conciliações realizadas anteriormente.">
      <div className="glass panel fade-up">
        <div className="panel-header">
          <div className="panel-icon" style={{ "--panel-grad": "var(--grad-violet)" }}><IconHistory size={17} /></div>
          <div>
            <h5 className="panel-title">Conciliações</h5>
            <p className="panel-subtitle">Clique para reabrir o detalhe</p>
          </div>
        </div>

        {erro && <div style={{ color: "var(--neg)" }}>{erro}</div>}

        <div style={{ overflowX: "auto" }}>
          <table className="recon-table">
            <thead>
              <tr>
                <th>Data</th><th>Arquivos</th>
                <th className="num">Conciliados</th><th className="num">Divergências</th>
                <th className="num">Pendentes</th><th className="num">% Conc.</th><th className="num">Valor conciliado</th>
              </tr>
            </thead>
            <tbody>
              {(lista ?? []).map((c) => (
                <tr key={c.id} style={{ cursor: "pointer" }} onClick={() => navigate(`/resultado/${c.id}`)}>
                  <td>{new Date(c.criadoEm).toLocaleString("pt-BR")}</td>
                  <td>{c.nomeArquivoA} × {c.nomeArquivoB}</td>
                  <td className="num">{c.qtdConciliados}</td>
                  <td className="num">{c.qtdDivergencias}</td>
                  <td className="num">{c.qtdSoEmA + c.qtdSoEmB}</td>
                  <td className="num">{c.percentualConciliado}%</td>
                  <td className="num">{fmtMoeda(c.valorConciliado)}</td>
                </tr>
              ))}
              {lista && lista.length === 0 && (
                <tr><td colSpan={7} className="muted" style={{ textAlign: "center", padding: "1.5rem" }}>Nenhuma conciliação ainda.</td></tr>
              )}
            </tbody>
          </table>
        </div>
      </div>
    </Layout>
  );
}
