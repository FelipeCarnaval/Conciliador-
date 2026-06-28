import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { IconScale, IconCheck, IconAlert, IconSwap, IconLock, IconUser } from "../components/icons";

export default function Login() {
  const [usuario, setUsuario] = useState("admin");
  const [senha, setSenha] = useState("");
  const [erro, setErro] = useState("");
  const [carregando, setCarregando] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();

  async function handleSubmit(e) {
    e.preventDefault();
    setErro("");
    setCarregando(true);
    try {
      await login(usuario, senha);
      navigate("/");
    } catch {
      setErro("Usuário ou senha inválidos.");
    } finally {
      setCarregando(false);
    }
  }

  const destaques = [
    { icone: <IconSwap size={18} />, texto: "Cruza dois arquivos (banco × sistema) em segundos" },
    { icone: <IconCheck size={18} />, texto: "Mostra o que bate, o que falta e divergências" },
    { icone: <IconAlert size={18} />, texto: "Relatório exportável em Excel e PDF" },
  ];

  return (
    <div className="login-screen">
      <aside className="login-aside">
        <div className="login-aside-content">
          <div className="brand-chip" style={{ marginBottom: "2.5rem" }}>
            <span className="brand-mark"><IconScale size={18} /></span>
            <strong style={{ fontFamily: "Sora, sans-serif", fontSize: "1.05rem", color: "#fff" }}>ConciliaFácil</strong>
          </div>

          <h1 style={{ color: "#fff", fontSize: "2.2rem", lineHeight: 1.22, marginBottom: "1rem" }}>
            Conciliação que era horas de planilha, agora em segundos
          </h1>
          <p style={{ color: "#c7c5e6", fontSize: "0.95rem", lineHeight: 1.6 }}>
            Suba o extrato do banco e os lançamentos do sistema. O ConciliaFácil casa
            automaticamente os registros e aponta divergências e pendências — sem digitação manual.
          </p>

          <div className="flex" style={{ flexDirection: "column", gap: "0.9rem", marginTop: "2.5rem" }}>
            {destaques.map((d) => (
              <div key={d.texto} className="center" style={{ color: "#e7e6f5", gap: "0.8rem" }}>
                {d.icone}
                <span style={{ fontSize: "0.88rem" }}>{d.texto}</span>
              </div>
            ))}
          </div>
        </div>
        <p style={{ color: "#8b87bd", fontSize: "0.78rem", position: "relative", zIndex: 1 }}>
          Dados fictícios — projeto de portfólio.
        </p>
      </aside>

      <div className="login-form-side">
        <div className="glass login-card fade-up">
          <div className="brand-mark" style={{ marginBottom: "1rem" }}><IconLock size={18} /></div>
          <h2 style={{ fontSize: "1.5rem", marginBottom: "0.25rem" }}>Bem-vindo</h2>
          <p style={{ color: "var(--text-medium)", fontSize: "0.86rem", marginBottom: "1.6rem" }}>
            Acesse para conciliar seus arquivos.
          </p>

          <form onSubmit={handleSubmit}>
            <div className="field" style={{ marginBottom: "1rem" }}>
              <label><IconUser size={14} /> Usuário</label>
              <input className="input" style={{ width: "100%" }} value={usuario} onChange={(e) => setUsuario(e.target.value)} required />
            </div>
            <div className="field" style={{ marginBottom: "1rem" }}>
              <label><IconLock size={14} /> Senha</label>
              <input type="password" className="input" style={{ width: "100%" }} value={senha} onChange={(e) => setSenha(e.target.value)} required />
            </div>

            {erro && (
              <div style={{ color: "var(--neg)", background: "var(--neg-bg)", padding: "0.6rem 0.8rem", borderRadius: "var(--radius-sm)", fontSize: "0.85rem", marginBottom: "1rem" }}>
                {erro}
              </div>
            )}

            <button type="submit" className="btn-grad" style={{ width: "100%" }} disabled={carregando}>
              {carregando ? "Entrando..." : "Entrar"}
            </button>
            <p style={{ color: "var(--text-soft)", fontSize: "0.8rem", marginTop: "1rem", textAlign: "center" }}>
              Demo: admin / admin123
            </p>
          </form>
        </div>
      </div>
    </div>
  );
}
