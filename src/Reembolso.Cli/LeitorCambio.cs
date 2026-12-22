using System.Text.Json;
using Reembolso.Core;

namespace Reembolso.Cli;

/// <summary>Lê e valida o arquivo de câmbio (spec 4.1.2, RN-012). Problema vira <see cref="SolicitacaoInvalidaException"/>.</summary>
public static class LeitorCambio
{
    public static TabelaCambio LerArquivo(string caminho)
    {
        using var documento = LeitorJson.LerDocumento(caminho, "câmbio");
        return Montar(documento.RootElement);
    }

    public static TabelaCambio Ler(string json)
    {
        using var documento = LeitorJson.Analisar(json);
        return Montar(documento.RootElement);
    }

    private static TabelaCambio Montar(JsonElement raiz)
    {
        if (raiz.ValueKind != JsonValueKind.Object)
        {
            throw new SolicitacaoInvalidaException("O câmbio deve ser um objeto JSON.");
        }

        LeitorJson.ExigirMoedaBaseBrl(raiz);

        var taxas = new Dictionary<DateOnly, IReadOnlyDictionary<string, decimal>>();
        foreach (var dia in LeitorJson.Objeto(raiz, "taxas", "taxas").EnumerateObject())
        {
            var caminhoDia = $"taxas.{dia.Name}";
            var data = LeitorJson.ComoData(dia.Name, caminhoDia);
            if (taxas.ContainsKey(data))
            {
                throw new SolicitacaoInvalidaException($"{caminhoDia}: data repetida.");
            }

            var moedas = new Dictionary<string, decimal>(StringComparer.Ordinal);
            foreach (var moeda in LeitorJson.ComoObjeto(dia.Value, caminhoDia).EnumerateObject())
            {
                var campo = $"{caminhoDia}.{moeda.Name}";
                var codigo = moeda.Name.ToUpperInvariant();
                if (moedas.ContainsKey(codigo))
                {
                    throw new SolicitacaoInvalidaException($"{caminhoDia}: moeda repetida '{moeda.Name}'.");
                }

                var taxa = LeitorJson.ComoNumero(moeda.Value, campo);
                if (taxa <= 0)
                {
                    throw new SolicitacaoInvalidaException($"{campo}: a taxa deve ser maior que zero.");
                }

                LeitorJson.ExigirFaixa(taxa, campo, 0m, LeitorJson.TetoTaxa);
                LeitorJson.ExigirAteDuasCasas(taxa, campo);
                moedas[codigo] = taxa;
            }

            taxas[data] = moedas;
        }

        return new TabelaCambio(taxas);
    }
}
