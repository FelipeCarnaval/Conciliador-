# ConciliaFácil — Conciliador Inteligente de Lançamentos

Automação que substitui a conciliação financeira manual (cruzar dois arquivos linha a linha por horas) por um processo automático: você sobe o **extrato do banco** e os **lançamentos do sistema**, e em segundos o ConciliaFácil mostra o que **bate**, o que **falta** e as **divergências de valor** — com relatório exportável.

> 100% local e gratuito. Sem nenhuma IA paga, sem chave de API, sem serviço externo. A "inteligência" é algoritmo de casamento + similaridade de texto.

## Por que existe
Praticamente toda empresa concilia finanças manualmente. É lento, repetitivo e cheio de erro. Este projeto automatiza esse cruzamento e foi feito para ser **testado em casa** sem custo.

## Stack
- **Backend:** ASP.NET Core 9 (C#) · EF Core · PostgreSQL · JWT
- **Parsing/Export:** CsvHelper · ClosedXML · QuestPDF (CSV/Excel/OFX e relatórios Excel/PDF)
- **Frontend:** React + Vite · React Router · Recharts · design system próprio (tema claro/escuro)
- **Conciliação:** algoritmo em fases + similaridade de texto (Levenshtein) — **sem IA**

## Como funciona o motor de conciliação
Casamento 1‑para‑1 (cada lançamento é usado uma vez), em fases:
1. **Exato** — mesmo valor e data dentro da tolerância → *Conciliado*
2. **Por documento** — mesmo nº de documento + valor igual → *Conciliado*
3. **Divergência** — documento (ou descrição+data) casa, mas o **valor difere** → *Divergência* (mostra o delta)
4. **Provável** — mesmo valor, janela de data maior e descrição parecida → *Provável match* (revisar)
5. **Sobras** — *Só no arquivo A* / *Só no arquivo B*

Detecção de colunas é automática e tolera acentos; números (`1.234,56`) e datas em vários formatos são interpretados no padrão brasileiro.

## Como rodar (local)
Pré‑requisitos: .NET 9 SDK, Node 18+, PostgreSQL.

1. **Banco** — crie o database e ajuste a connection string:
   ```sql
   CREATE DATABASE conciliador;
   ```
   A string fica em `backend/Conciliador.Api/appsettings.Development.json` (não versionado).

2. **Backend** (porta 5180):
   ```bash
   cd backend/Conciliador.Api
   dotnet run
   ```
   As migrations são aplicadas automaticamente no start.

3. **Frontend** (porta 5175):
   ```bash
   cd frontend
   cp .env.example .env
   npm install
   npm run dev
   ```

4. Abra **http://localhost:5175**, entre com **admin / admin123** e clique em **Usar exemplo** para testar na hora.

## Telas
- **Upload** — dois dropzones (arquivo A × B), tolerância de datas e botão "usar exemplo"
- **Resultado** — KPIs, donut de distribuição, abas (Conciliados / Divergências / Prováveis / Só no A / Só no B) e exportação Excel/PDF
- **Histórico** — conciliações anteriores salvas no banco

## Formatos aceitos
CSV (`;` ou `,`), Excel (`.xlsx`) e OFX. Há arquivos de amostra em `backend/Conciliador.Api/Exemplos/`.
