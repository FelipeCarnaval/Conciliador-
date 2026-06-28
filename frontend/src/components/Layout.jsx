import { Link, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useTheme } from "../context/ThemeContext";
import { IconScale, IconUpload, IconHistory, IconSun, IconMoon, IconLogout } from "./icons";

export default function Layout({ titulo, subtitulo, children }) {
  const { logout } = useAuth();
  const { tema, alternar } = useTheme();
  const { pathname } = useLocation();
  const navigate = useNavigate();

  function sair() {
    logout();
    navigate("/login");
  }

  const linkAtivo = (p) => (pathname === p ? { color: "var(--c-violet-1)" } : {});

  return (
    <div className="app-wrap">
      <div className="topbar">
        <div className="topbar-title">
          <div className="brand-chip">
            <span className="brand-mark"><IconScale size={18} /></span>
            <span className="brand-name">ConciliaFácil</span>
          </div>
          <h1>{titulo}</h1>
          {subtitulo && <p>{subtitulo}</p>}
        </div>

        <div className="topbar-actions">
          <Link to="/" className="theme-toggle" style={linkAtivo("/")} title="Nova conciliação">
            <IconUpload size={16} /> Conciliar
          </Link>
          <Link to="/historico" className="theme-toggle" style={linkAtivo("/historico")} title="Histórico">
            <IconHistory size={16} /> Histórico
          </Link>
          <button className="theme-toggle" onClick={alternar} aria-label="Alternar tema" title="Alternar tema">
            {tema === "dark" ? <IconSun size={17} /> : <IconMoon size={17} />}
          </button>
          <button className="theme-toggle" onClick={sair} aria-label="Sair" title="Sair">
            <IconLogout size={17} />
          </button>
        </div>
      </div>

      {children}
    </div>
  );
}
