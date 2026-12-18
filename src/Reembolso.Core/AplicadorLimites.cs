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
    private readonly Politica _politica;

    public AplicadorLimites(Politica politica)
    {
        ArgumentNullException.ThrowIfNull(politica);
        _politica = politica;
    }

    /// <summary>
    /// RN-010: limite diário de alimentação e transporte urbano, por data e categoria, consumido na
    /// ordem da entrada. <paramref name="sobreviventes"/> já passou pelas regras eliminatórias, e os
    /// itens de outras categorias (a hospedagem tem regra própria) são ignorados aqui. Devolve uma
    /// decisão por item considerado, na mesma ordem relativa.
    /// </summary>
    public IReadOnlyList<DecisaoLimite> AplicarDiarios(
        IReadOnlyList<DespesaNormalizada> sobreviventes,
        IReadOnlySet<DateOnly> diasDeViagem)
    {
        ArgumentNullException.ThrowIfNull(sobreviventes);
        ArgumentNullException.ThrowIfNull(diasDeViagem);

        var consumidoPorDia = new Dictionary<(DateOnly Data, CategoriaPolitica Categoria), List<(string Id, decimal Pago)>>();
        var decisoes = new List<DecisaoLimite>();

        foreach (var item in sobreviventes)
        {
            var categoria = CategoriasPolitica.Reconhecer(item.CategoriaPadronizada);
            if (categoria is not (CategoriaPolitica.Alimentacao or CategoriaPolitica.TransporteUrbano))
            {
                continue;
            }

            var data = item.Despesa.Data;
            var emViagem = diasDeViagem.Contains(data);
            var limite = _politica.LimiteDiario(categoria.Value, emViagem);

            var chave = (data, categoria.Value);
            if (!consumidoPorDia.TryGetValue(chave, out var consumos))
            {
                consumos = [];
                consumidoPorDia[chave] = consumos;
            }

            var restante = limite - consumos.Sum(c => c.Pago);
            var valor = item.ValorArredondado;
            var consumidores = consumos.Where(c => c.Pago > 0).Select(c => c.Id).ToList();

            DecisaoLimite decisao;
            if (restante <= 0)
            {
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Recusado, Motivo.LimiteEsgotado, 0m, limite,
                    ModelosJustificativa.LimiteEsgotado(categoria.Value, limite, emViagem, consumidores));
            }
            else if (valor <= restante)
            {
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Aprovado, Motivo.DentroDoLimite, valor, limite,
                    ModelosJustificativa.DentroDoLimiteDiario(categoria.Value, limite, emViagem));
            }
            else
            {
                var excedente = valor - restante;
                var justificativa = consumidores.Count == 0
                    ? ModelosJustificativa.LimiteExcedidoDiario(categoria.Value, limite, emViagem, excedente)
                    : ModelosJustificativa.LimiteExcedidoDiarioComConsumo(
                        categoria.Value, limite, emViagem, restante, consumidores, excedente);
                decisao = new DecisaoLimite(
                    item.Despesa.Id, Status.Parcial, Motivo.LimiteExcedido, restante, limite, justificativa);
            }

            consumos.Add((item.Despesa.Id, decisao.ValorReembolsavel));
            decisoes.Add(decisao);
        }

        return decisoes;
    }
}
