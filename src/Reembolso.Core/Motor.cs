using Reembolso.Core.Dominio;
using Reembolso.Core.Regras;

namespace Reembolso.Core;

/// <summary>
/// Orquestra as regras na ordem da spec, seção 8: padroniza (RN-001, RN-002), descarta cópias (RN-006),
/// apura os dias de viagem (RN-008, RN-009), aplica as regras eliminatórias em sequência (RN-003 a RN-008)
/// e, por último, os limites (RN-010, RN-011) sobre quem sobreviveu, na ordem da entrada.
/// </summary>
public sealed class Motor
{
    private readonly PoliticaAplicada _politica;
    private readonly AplicadorLimites _limites;

    // A ordem desta lista é a da spec, seção 8 (DT-003). A primeira regra que elimina define o motivo.
    private readonly IReadOnlyList<IRegraEliminatoria> _regras =
    [
        new RegraValorPositivo(),
        new RegraPeriodo(),
        new RegraCategoriaDaPolitica(),
        new RegraDuplicata(),
        new RegraNotaFiscal(),
        new RegraDiariasValidas(),
    ];

    // Provisório até a T-028: recebe a política já resolvida (RN-013); depois recebe a Politica e a TabelaCambio.
    public Motor(PoliticaAplicada politica)
    {
        ArgumentNullException.ThrowIfNull(politica);

        _politica = politica;
        _limites = new AplicadorLimites(politica);
    }

    public Resultado Calcular(Solicitacao solicitacao)
    {
        ArgumentNullException.ThrowIfNull(solicitacao);

        var periodo = solicitacao.Periodo;
        var normalizadas = Normalizador.Normalizar(solicitacao.Despesas);
        var duplicatas = ResolvedorDuplicatas.Resolver(normalizadas, periodo);
        var diasDeViagem = CalendarioViagem.ApurarDiasDeViagem(normalizadas, duplicatas.Copias, periodo);
        var contexto = new ContextoAvaliacao(periodo, _politica, duplicatas.Copias, duplicatas.MantidasComNotaHerdada);

        var eliminadas = new Dictionary<int, Eliminacao>();
        var sobreviventes = new List<DespesaNormalizada>();
        foreach (var despesa in normalizadas)
        {
            var eliminacao = _regras
                .Select(regra => regra.Avaliar(despesa, contexto))
                .FirstOrDefault(decisao => decisao is not null);

            if (eliminacao is null)
            {
                sobreviventes.Add(despesa);
            }
            else
            {
                eliminadas[despesa.Posicao] = eliminacao;
            }
        }

        var decisoesDeLimite = _limites.AplicarDiarios(sobreviventes, diasDeViagem)
            .Concat(_limites.AplicarHospedagem(sobreviventes, periodo))
            .ToDictionary(decisao => decisao.Id);

        var itens = normalizadas
            .Select(despesa => MontarItem(despesa, eliminadas, decisoesDeLimite, diasDeViagem))
            .ToList();

        return new Resultado(solicitacao.Colaborador, periodo, _politica, Somar(itens), itens);
    }

    private static ResultadoItem MontarItem(
        DespesaNormalizada despesa,
        IReadOnlyDictionary<int, Eliminacao> eliminadas,
        IReadOnlyDictionary<string, DecisaoLimite> decisoesDeLimite,
        IReadOnlySet<DateOnly> diasDeViagem)
    {
        var emViagem = diasDeViagem.Contains(despesa.Despesa.Data);

        if (eliminadas.TryGetValue(despesa.Posicao, out var eliminacao))
        {
            return new ResultadoItem(
                despesa.Despesa.Id,
                despesa.Despesa.Data,
                despesa.CategoriaPadronizada,
                despesa.Despesa.Moeda.ToUpperInvariant(),
                despesa.ValorOriginal,
                despesa.Taxa,
                despesa.DataTaxa,
                despesa.ValorArredondado,
                0m,
                eliminacao.Status,
                eliminacao.Motivo,
                eliminacao.Justificativa,
                emViagem,
                null);
        }

        // Quem passou pelas regras eliminatórias está numa categoria da política e tem uma decisão de limite.
        var limite = decisoesDeLimite[despesa.Despesa.Id];
        return new ResultadoItem(
            despesa.Despesa.Id,
            despesa.Despesa.Data,
            despesa.CategoriaPadronizada,
            despesa.Despesa.Moeda.ToUpperInvariant(),
            despesa.ValorOriginal,
            despesa.Taxa,
            despesa.DataTaxa,
            despesa.ValorArredondado,
            limite.ValorReembolsavel,
            limite.Status,
            limite.Motivo,
            limite.Justificativa,
            emViagem,
            limite.LimiteAplicado);
    }

    /// <summary>Spec 4.2: o total solicitado não inclui os itens ignorados; o não reembolsável é a diferença.</summary>
    private static Resumo Somar(IReadOnlyList<ResultadoItem> itens)
    {
        var solicitado = itens
            .Where(item => item.Status != Status.Ignorado)
            .Sum(item => item.ValorSolicitado ?? 0m);
        var reembolsavel = itens.Sum(item => item.ValorReembolsavel);

        return new Resumo(solicitado, reembolsavel, solicitado - reembolsavel);
    }
}
