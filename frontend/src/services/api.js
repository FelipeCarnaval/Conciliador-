import axios from "axios";

const BASE = import.meta.env.VITE_API_URL || "http://localhost:5180/api";

const api = axios.create({ baseURL: BASE });

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

export function login(usuario, senha) {
  return api.post("/auth/login", { usuario, senha }).then((r) => r.data);
}

export function preview(arquivo) {
  const fd = new FormData();
  fd.append("arquivo", arquivo);
  return api.post("/conciliacao/preview", fd).then((r) => r.data);
}

export function conciliar({ arquivoA, arquivoB, toleranciaDias, mapeamentoA, mapeamentoB }) {
  const fd = new FormData();
  fd.append("arquivoA", arquivoA);
  fd.append("arquivoB", arquivoB);
  fd.append("toleranciaDias", String(toleranciaDias ?? 2));
  if (mapeamentoA) fd.append("mapeamentoA", JSON.stringify(mapeamentoA));
  if (mapeamentoB) fd.append("mapeamentoB", JSON.stringify(mapeamentoB));
  return api.post("/conciliacao", fd).then((r) => r.data);
}

export function getHistorico() {
  return api.get("/conciliacao").then((r) => r.data);
}

export function getDetalhe(id) {
  return api.get(`/conciliacao/${id}`).then((r) => r.data);
}

// Baixa um arquivo de amostra do backend e devolve como File (para alimentar a conciliação).
export async function getExemplo(qual) {
  const resp = await api.get(`/exemplo/${qual}`, { responseType: "blob" });
  const nome = qual === "a" ? "extrato.csv" : "lancamentos.csv";
  return new File([resp.data], nome, { type: "text/csv" });
}

export async function baixarExport(id, formato) {
  const resp = await api.get(`/conciliacao/${id}/export/${formato}`, { responseType: "blob" });
  const ext = formato === "excel" ? "xlsx" : "pdf";
  const url = window.URL.createObjectURL(new Blob([resp.data]));
  const link = document.createElement("a");
  link.href = url;
  link.download = `conciliacao.${ext}`;
  document.body.appendChild(link);
  link.click();
  link.remove();
  window.URL.revokeObjectURL(url);
}

export default api;
