// Formatação automática de números no estilo de dashboards premium.

export function fmtCompact(n) {
  const v = Number(n) || 0;
  if (Math.abs(v) >= 1_000_000) return (v / 1_000_000).toFixed(1).replace(".0", "") + "M";
  if (Math.abs(v) >= 1_000) return (v / 1_000).toFixed(1).replace(".0", "") + "k";
  return String(Math.round(v));
}

export function fmtInt(n) {
  return Math.round(Number(n) || 0).toLocaleString("pt-BR");
}

export function fmtMoeda(n) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" }).format(Number(n) || 0);
}

export function fmtMoedaCompacta(n) {
  const v = Number(n) || 0;
  if (Math.abs(v) >= 1_000_000) return "R$ " + (v / 1_000_000).toFixed(1).replace(".0", "") + "M";
  if (Math.abs(v) >= 1_000) return "R$ " + (v / 1_000).toFixed(1).replace(".0", "") + "k";
  return fmtMoeda(v);
}

export function fmtPct(n, casas = 1) {
  return `${(Number(n) || 0).toFixed(casas)}%`;
}

// Variação % entre a 2ª e a 1ª metade de uma série — direção da tendência.
export function calcDelta(serie, { media = false } = {}) {
  if (!serie || serie.length < 2) return 0;
  const meio = Math.floor(serie.length / 2);
  const a = serie.slice(0, meio);
  const b = serie.slice(meio);
  const agg = (arr) => (media ? arr.reduce((s, x) => s + x, 0) / arr.length : arr.reduce((s, x) => s + x, 0));
  const base = agg(a);
  const atual = agg(b);
  if (base === 0) return atual === 0 ? 0 : 100;
  return ((atual - base) / base) * 100;
}

// Paleta de gradientes reutilizada em cards e gráficos.
export const GRADIENTES = {
  violet: { css: "var(--grad-violet)", c1: "#6366f1", c2: "#8b5cf6" },
  cyan: { css: "var(--grad-cyan)", c1: "#22d3ee", c2: "#3b82f6" },
  coral: { css: "var(--grad-coral)", c1: "#fb7185", c2: "#f59e0b" },
  green: { css: "var(--grad-green)", c1: "#34d399", c2: "#10b981" },
};

export const PALETA = [GRADIENTES.violet, GRADIENTES.cyan, GRADIENTES.coral, GRADIENTES.green];
