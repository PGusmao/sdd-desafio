using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Cli;

/// <summary>Escreve o <see cref="Resultado"/> no JSON da spec 4.2, determinístico e com acentos legíveis (DT-004).</summary>
public static class EscritorResultado
{
    private static readonly UTF8Encoding Utf8SemBom = new(encoderShouldEmitUTF8Identifier: false);

    public static string Serializar(Resultado resultado)
    {
        ArgumentNullException.ThrowIfNull(resultado);

        using var memoria = new MemoryStream();
        Escrever(resultado, memoria);
        return Utf8SemBom.GetString(memoria.ToArray());
    }

    /// <summary>Escreve em UTF-8, sem BOM. A gravação segura em arquivo é da T-016.</summary>
    public static void Escrever(Resultado resultado, Stream destino)
    {
        ArgumentNullException.ThrowIfNull(resultado);
        ArgumentNullException.ThrowIfNull(destino);

        var opcoes = new JsonWriterOptions
        {
            Indented = true,
            IndentCharacter = ' ',
            IndentSize = 2,
            NewLine = "\n",
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        using var json = new Utf8JsonWriter(destino, opcoes);
        json.WriteStartObject();

        json.WriteStartObject("colaborador");
        json.WriteString("id", resultado.Colaborador.Id);
        json.WriteString("nome", resultado.Colaborador.Nome);
        json.WriteString("centro_custo", resultado.Colaborador.CentroCusto);
        json.WriteEndObject();

        json.WriteStartObject("periodo");
        json.WriteString("competencia", resultado.Periodo.Competencia);
        json.WriteString("inicio", Data(resultado.Periodo.Inicio));
        json.WriteString("fim", Data(resultado.Periodo.Fim));
        json.WriteEndObject();

        EscreverPolitica(json, resultado.PoliticaAplicada);

        json.WriteStartObject("resumo");
        Dinheiro(json, "total_solicitado", resultado.Resumo.TotalSolicitado);
        Dinheiro(json, "total_reembolsavel", resultado.Resumo.TotalReembolsavel);
        Dinheiro(json, "total_nao_reembolsavel", resultado.Resumo.TotalNaoReembolsavel);
        json.WriteEndObject();

        json.WriteStartArray("itens");
        foreach (var item in resultado.Itens)
        {
            json.WriteStartObject();
            json.WriteString("id", item.Id);
            json.WriteString("data", Data(item.Data));
            json.WriteString("categoria", item.Categoria);
            json.WriteString("moeda", item.Moeda);
            Dinheiro(json, "valor_original", item.ValorOriginal);
            Taxa(json, item.Taxa);
            if (item.DataTaxa is { } dataTaxa)
            {
                json.WriteString("data_taxa", Data(dataTaxa));
            }
            else
            {
                json.WriteNull("data_taxa");
            }

            Dinheiro(json, "valor_solicitado", item.ValorSolicitado);
            Dinheiro(json, "valor_reembolsavel", item.ValorReembolsavel);
            json.WriteString("status", TextoStatus(item.Status));
            json.WriteString("motivo", CodigoMotivo(item.Motivo));
            json.WriteString("justificativa", item.Justificativa);
            json.WriteBoolean("em_viagem", item.EmViagem);
            if (item.LimiteAplicado is { } limite)
            {
                Dinheiro(json, "limite_aplicado", limite);
            }
            else
            {
                json.WriteNull("limite_aplicado");
            }

            json.WriteEndObject();
        }

        json.WriteEndArray();
        json.WriteEndObject();
        json.Flush();
    }

    private static void EscreverPolitica(Utf8JsonWriter json, PoliticaAplicada politica)
    {
        json.WriteStartObject("politica");
        json.WriteString("versao", politica.Versao);
        json.WriteString("vigencia", Data(politica.Vigencia));
        json.WriteString("centro_custo", politica.CentroCusto);
        json.WriteString("origem", TextoOrigem(politica.Origem));
        Dinheiro(json, "nota_fiscal_acima_de", politica.PisoNotaFiscal);
        Dinheiro(json, "acrescimo_em_viagem_percentual", politica.AcrescimoViagemPercentual);

        // Lista montada à mão: um limite por linha, como no exemplo da spec 4.2 (o Utf8JsonWriter não alinha valores crus).
        var linhas = politica.Limites.Select(l => string.Create(
            CultureInfo.InvariantCulture,
            $"      {{ \"categoria\": \"{Escapar(l.Categoria)}\", \"limite\": {Numero(l.Limite)}, \"periodicidade\": \"{TextoPeriodicidade(l.Periodicidade)}\", \"origem\": \"{TextoOrigem(l.Origem)}\" }}"));
        var lista = politica.Limites.Count == 0 ? "[]" : "[\n" + string.Join(",\n", linhas) + "\n    ]";
        json.WritePropertyName("limites");
        json.WriteRawValue(lista, skipInputValidation: false);
        json.WriteEndObject();
    }

    private static string Escapar(string texto)
        => JsonEncodedText.Encode(texto, JavaScriptEncoder.UnsafeRelaxedJsonEscaping).ToString();

    private static string Numero(decimal valor)
        => decimal.Round(valor, 2, MidpointRounding.AwayFromZero).ToString("0.0#", CultureInfo.InvariantCulture);

    // Taxa de câmbio: reais por unidade (RN-014); nula em BRL e em MOEDA_SEM_TAXA.
    private static void Taxa(Utf8JsonWriter json, decimal? taxa)
    {
        if (taxa is { } t)
        {
            json.WritePropertyName("taxa_cambio");
            json.WriteRawValue(decimal.Round(t, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture), skipInputValidation: false);
        }
        else
        {
            json.WriteNull("taxa_cambio");
        }
    }

    private static string TextoOrigem(OrigemPolitica origem) => origem switch
    {
        OrigemPolitica.CentroCusto => "centro_custo",
        OrigemPolitica.Padrao => "padrao",
        _ => throw new ArgumentOutOfRangeException(nameof(origem), origem, null),
    };

    private static string TextoPeriodicidade(Periodicidade periodicidade) => periodicidade switch
    {
        Periodicidade.Dia => "dia",
        Periodicidade.Diaria => "diaria",
        _ => throw new ArgumentOutOfRangeException(nameof(periodicidade), periodicidade, null),
    };

    private static string Data(DateOnly data) => data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    // Número JSON com no mínimo uma e no máximo duas casas (como no exemplo da spec: 60.0, 72.5), sempre com ponto.
    private static void Dinheiro(Utf8JsonWriter json, string nome, decimal valor)
    {
        var arredondado = decimal.Round(valor, 2, MidpointRounding.AwayFromZero);
        json.WritePropertyName(nome);
        json.WriteRawValue(arredondado.ToString("0.0#", CultureInfo.InvariantCulture), skipInputValidation: false);
    }

    private static void Dinheiro(Utf8JsonWriter json, string nome, decimal? valor)
    {
        if (valor is { } presente)
        {
            Dinheiro(json, nome, presente);
        }
        else
        {
            json.WriteNull(nome);
        }
    }

    private static string TextoStatus(Status status) => status switch
    {
        Status.Aprovado => "aprovado",
        Status.Parcial => "parcial",
        Status.Recusado => "recusado",
        Status.Ignorado => "ignorado",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    private static string CodigoMotivo(Motivo motivo) => motivo switch
    {
        Motivo.DentroDoLimite => "DENTRO_DO_LIMITE",
        Motivo.LimiteExcedido => "LIMITE_EXCEDIDO",
        Motivo.LimiteEsgotado => "LIMITE_ESGOTADO",
        Motivo.SemNotaFiscal => "SEM_NOTA_FISCAL",
        Motivo.Duplicata => "DUPLICATA",
        Motivo.CategoriaNaoReembolsavel => "CATEGORIA_NAO_REEMBOLSAVEL",
        Motivo.ForaDoPeriodo => "FORA_DO_PERIODO",
        Motivo.ValorNaoPositivo => "VALOR_NAO_POSITIVO",
        Motivo.DiariasInvalidas => "DIARIAS_INVALIDAS",
        Motivo.MoedaSemTaxa => "MOEDA_SEM_TAXA",
        Motivo.LancamentoForaDaPoliticaVigente => "LANCAMENTO_FORA_DA_POLITICA_VIGENTE",
        _ => throw new ArgumentOutOfRangeException(nameof(motivo), motivo, null),
    };
}
