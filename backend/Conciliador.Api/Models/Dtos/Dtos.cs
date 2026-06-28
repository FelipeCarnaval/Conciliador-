namespace Conciliador.Api.Models.Dtos;

public record LoginRequest(string Usuario, string Senha);
public record LoginResponse(string Token, DateTime ExpiraEm);

// Mapeamento de colunas informado pelo frontend (qual coluna é o quê em cada arquivo).
public record MapeamentoColuna(string? Data, string? Valor, string? Descricao, string? Documento);

public record ResumoConciliacao(
    int Id,
    DateTime CriadoEm,
    string NomeArquivoA,
    string NomeArquivoB,
    int TotalLinhasA,
    int TotalLinhasB,
    int QtdConciliados,
    int QtdDivergencias,
    int QtdProvaveis,
    int QtdSoEmA,
    int QtdSoEmB,
    decimal ValorConciliado,
    int ToleranciaDias,
    double PercentualConciliado
);

public record ItemDto(
    string Status,
    string? Data,
    string Descricao,
    string? Documento,
    decimal? ValorA,
    decimal? ValorB,
    decimal? Delta,
    int? Similaridade
);

public record ResultadoConciliacao(ResumoConciliacao Resumo, List<ItemDto> Itens);

// Prévia das colunas detectadas em cada arquivo (para a tela de mapeamento).
public record PreviewArquivo(List<string> Colunas, List<Dictionary<string, string>> Amostra);
