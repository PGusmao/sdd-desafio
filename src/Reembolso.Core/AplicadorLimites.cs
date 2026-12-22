using Reembolso.Core.Dominio;
using Reembolso.Core.Justificativas;

namespace Reembolso.Core;

/// <summary>Decisão da fase de limite (RN-010 e RN-011) para um item que passou pelas regras eliminatórias.</summary>
public sealed record DecisaoLimite(
    string Id,
    Status Status,
    Motivo Motivo,
    decimal ValorReembolsavel,
    decimal LimiteAplicado,
    string Justificativa);

/// <summary>Aplica os limites da política aos itens que sobreviveram às regras eliminatórias.</summary>
public sealed class AplicadorLimites
{
    private readonly PoliticaAplicada _politica;

    public AplicadorLimites(PoliticaAplicada politica)
    {
        ArgumentNullException.ThrowIfNull(politica);
        _politica = politica;
    }

    /// <summary>
    /// RN-010: limite diário das categorias de periodicidade <see cref="Periodicidade.Dia"/> da política aplicada,
    /// por data e categoria, consumido na ordem da entrada. <paramref name="sobreviventes"/> já passou pelas
    /// regras eliminatórias, e os itens de periodicidade <see cref="Periodicidade.Diaria"/> (a hospedagem tem
    /// regra própria) são ignorados aqui. Devolve uma
    /// decisão por item considerado, na mesma ordem relativa.
    /// </summary>
    public IReadOnlyList<DecisaoLimite> AplicarDiarios(
        IReadOnlyList<DespesaNormalizada> sobreviventes,
        IReadOnlySet<DateOnly> diasDeViagem)
    {
        ArgumentNullException.ThrowIfNull(sobreviventes);
        ArgumentNullException.ThrowIfNull(diasDeViagem);

        var consumidoPorDia = new Dictionary<(DateOnly Data, string Categoria), List<(string Id, decimal Pago)>>();
        var decisoes = new List<DecisaoLimite>();

        foreach (var item in sobreviventes)
        {
            var categoria = item.CategoriaPadronizada;
            var limiteDaCategoria = _politica.LimiteDe(categoria);
            if (limiteDaCategoria is not { Periodicidade: Periodicidade.Dia })
            {
                continue;
            }

            var data = item.Despesa.Data;
            var emViagem = diasDeViagem.Contains(data);
            var limite = LimiteDoDia(limiteDaCategoria.Limite, emViagem);

            var chave = (data, categoria);
            if (!consumidoPorDia.TryGetValue(chave, out var consumos))
            {
                consumos = [];
                consumidoPorDia[chave] = consumos;
            }

            var restante = limite - consumos.Sum(c => c.Pago);
            var valor = item.ValorEmBrl;
            var consumidores = consumos.Where(c => c.Pago > 0).Select(c => c.Id).ToList();

            DecisaoLimite decisao;
            if (restante <= 0)
            {
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Recusado, Motivo.LimiteEsgotado, 0m, limite,
                    ModelosJustificativa.LimiteEsgotado(categoria, limite, emViagem, _politica.AcrescimoViagemPercentual, consumidores));
            }
            else if (valor <= restante)
            {
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Aprovado, Motivo.DentroDoLimite, valor, limite,
                    ModelosJustificativa.DentroDoLimiteDiario(categoria, limite, emViagem, _politica.AcrescimoViagemPercentual));
            }
            else
            {
                var excedente = valor - restante;
                var justificativa = consumidores.Count == 0
                    ? ModelosJustificativa.LimiteExcedidoDiario(categoria, limite, emViagem, _politica.AcrescimoViagemPercentual, excedente)
                    : ModelosJustificativa.LimiteExcedidoDiarioComConsumo(
                        categoria, limite, emViagem, _politica.AcrescimoViagemPercentual, restante, consumidores, excedente);
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Parcial, Motivo.LimiteExcedido, restante, limite, justificativa);
            }

            consumos.Add((item.Despesa.Id, decisao.ValorReembolsavel));
            decisoes.Add(decisao);
        }

        return decisoes;
    }

    /// <summary>
    /// RN-011: limite de hospedagem por despesa, igual ao limite da categoria <c>hospedagem</c> da política aplicada
    /// (<see cref="Periodicidade.Diaria"/>) vezes as diárias lidas da descrição (RN-008). Cada hospedagem tem limite próprio, sem dividir com
    /// outras, e a viagem não o amplia. Itens de outras categorias são ignorados aqui. Devolve uma
    /// decisão por hospedagem, na ordem recebida; o excedente é cortado e nunca há limite esgotado.
    /// </summary>
    public IReadOnlyList<DecisaoLimite> AplicarHospedagem(
        IReadOnlyList<DespesaNormalizada> sobreviventes,
        Periodo periodo)
    {
        ArgumentNullException.ThrowIfNull(sobreviventes);
        ArgumentNullException.ThrowIfNull(periodo);

        var decisoes = new List<DecisaoLimite>();

        foreach (var item in sobreviventes)
        {
            if (!CategoriasPolitica.EhHospedagem(item.CategoriaPadronizada)
                || _politica.LimiteDe(CategoriasPolitica.Hospedagem) is not { } limiteDaDiaria)
            {
                continue;
            }

            var porDiaria = limiteDaDiaria.Limite;
            // Quem chega aqui passou pela RegraDiariasValidas: a quantidade nunca é inválida.
            var diarias = CalendarioViagem.ExtrairDiarias(item.Despesa.Descricao, periodo)
                ?? throw new InvalidOperationException(
                    $"A hospedagem '{item.Despesa.Id}' chegou ao limite com quantidade de diárias inválida.");
            var limite = porDiaria * diarias;
            var valor = item.ValorEmBrl;

            decisoes.Add(valor <= limite
                ? new DecisaoLimite(
                    item.Despesa.Id, Status.Aprovado, Motivo.DentroDoLimite, valor, limite,
                    ModelosJustificativa.DentroDoLimiteHospedagem(limite, diarias, porDiaria))
                : new DecisaoLimite(
                    item.Despesa.Id, Status.Parcial, Motivo.LimiteExcedido, limite, limite,
                    ModelosJustificativa.LimiteExcedidoHospedagem(limite, diarias, porDiaria, valor - limite)));
        }

        return decisoes;
    }

    /// <summary>Limite do dia; em viagem, ampliado pelo acréscimo da política e arredondado pela RN-001 (RN-010).</summary>
    private decimal LimiteDoDia(decimal limite, bool emViagem) =>
        emViagem
            ? Math.Round(limite * (1m + _politica.AcrescimoViagemPercentual / 100m), 2, MidpointRounding.AwayFromZero)
            : limite;
}
