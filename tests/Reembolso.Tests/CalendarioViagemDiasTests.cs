using Reembolso.Core;
using Reembolso.Core.Dominio;

namespace Reembolso.Tests;

public class CalendarioViagemDiasTests
{
    // Período de julho/2026, o mesmo do exemplo da spec (d-010 em 14/07).
    private static readonly Periodo Julho = new("2026-07", new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 31));

    private static DespesaNormalizada Item(
        string id,
        int posicao,
        DateOnly data,
        string descricao,
        decimal valor = 800.00m,
        bool nota = true,
        string categoria = "hospedagem",
        string fornecedor = "Hotel Centro") =>
        Normalizador.Normalizar(new Despesa(id, data, categoria, descricao, fornecedor, valor, nota), posicao);

    private static IReadOnlySet<DateOnly> Apurar(params DespesaNormalizada[] despesas) =>
        CalendarioViagem.ApurarDiasDeViagem(despesas, ResolvedorDuplicatas.Resolver(despesas, Julho).Copias, Julho);

    private static DateOnly Dia(int dia, int mes = 7, int ano = 2026) => new(ano, mes, dia);

    [Fact]
    public void RN009_DoCheckInAoCheckOut()
    {
        // Aceite da RN-009: d-010 (14/07, 2 diárias) → 14, 15 e 16/07; 17/07 não é dia de viagem.
        var dias = Apurar(Item("d-010", 0, Dia(14), "Hotel Rio - 2 diarias"));

        Assert.Equal(new HashSet<DateOnly> { Dia(14), Dia(15), Dia(16) }, dias);
        Assert.DoesNotContain(Dia(17), dias);
    }

    [Fact]
    public void RN009_HotelSemNota_ComprovaViagem()
    {
        // d-013: hospedagem de R$ 690,00 sem nota fiscal (AMB-009).
        var dias = Apurar(Item("d-013", 0, Dia(20), "Hotel", valor: 690.00m, nota: false));

        Assert.Equal(new HashSet<DateOnly> { Dia(20), Dia(21) }, dias);
    }

    [Fact]
    public void RN009_HotelForaDoPeriodo_NaoComprova()
    {
        // Check-in antes de `inicio` com diárias dentro do período: recusada, não comprova nada.
        var antes = Apurar(Item("h-1", 0, new DateOnly(2026, 6, 30), "Hotel 3 diarias"));
        Assert.Empty(antes);

        // Check-in depois de `fim`: também não comprova.
        var depois = Apurar(Item("h-2", 0, new DateOnly(2026, 8, 1), "Hotel 2 diarias"));
        Assert.Empty(depois);
    }

    [Fact]
    public void RN009_HotelDuplicado_SoOMantidoComprova()
    {
        // Spec: "2 diarias" (mantida) e cópia com "5 noites" → viagem cobre só D a D+2.
        var despesas = new[]
        {
            Item("h-1", 0, Dia(10), "Hotel Rio - 2 diarias"),
            Item("h-2", 1, Dia(10), "Hotel Rio - 5 noites"),
        };

        var copias = ResolvedorDuplicatas.Resolver(despesas, Julho).Copias;
        Assert.Equal("h-1", copias["h-2"]);

        var dias = CalendarioViagem.ApurarDiasDeViagem(despesas, copias, Julho);

        Assert.Equal(new HashSet<DateOnly> { Dia(10), Dia(11), Dia(12) }, dias);
        Assert.DoesNotContain(Dia(13), dias);
    }

    [Theory]
    [InlineData("0 diarias")]
    [InlineData("Hotel -2 diarias")]
    [InlineData("99999999 diarias")]
    [InlineData("0 diarias e 99999999 pernoites")]
    public void RN009_DiariasInvalidas_NaoComprovaViagem(string descricao)
    {
        var dias = Apurar(Item("h-1", 0, Dia(10), descricao));

        Assert.Empty(dias);
    }

    [Fact]
    public void RN009_ZeroAoLadoDeQuantidadeValida_ComprovaComAValida()
    {
        var dias = Apurar(Item("h-1", 0, Dia(10), "0 diarias e 2 pernoites"));

        Assert.Equal(new HashSet<DateOnly> { Dia(10), Dia(11), Dia(12) }, dias);
    }

    [Fact]
    public void RN009_HospedagemDuplicada_ViagemComAsDiariasDaMantida()
    {
        // h-1 tem nota, mas "0 diarias"; h-2 não tem nota e declara "2 pernoites": h-2 é a mantida
        // (RN-006) e a viagem cobre as 2 diárias dela, de 10 a 12/07.
        var despesas = new[]
        {
            Item("h-1", 0, Dia(10), "0 diarias", nota: true),
            Item("h-2", 1, Dia(10), "2 pernoites", nota: false),
        };

        var copias = ResolvedorDuplicatas.Resolver(despesas, Julho).Copias;
        Assert.Equal("h-2", copias["h-1"]);

        var dias = CalendarioViagem.ApurarDiasDeViagem(despesas, copias, Julho);

        Assert.Equal(new HashSet<DateOnly> { Dia(10), Dia(11), Dia(12) }, dias);
        Assert.DoesNotContain(Dia(13), dias);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-300)]
    public void RN009_HospedagemSemValorPositivo_NaoComprova(int valor)
    {
        var dias = Apurar(Item("h-1", 0, Dia(10), "Hotel 2 diarias", valor: valor));

        Assert.Empty(dias);
    }

    [Fact]
    public void RN009_DuasHospedagens_UnemOsDias()
    {
        var dias = Apurar(
            Item("h-1", 0, Dia(5), "Hotel A 1 diaria", fornecedor: "Hotel A"),
            Item("h-2", 1, Dia(6), "Hotel B 2 diarias", fornecedor: "Hotel B"));

        // 5 e 6 (h-1) ∪ 6, 7 e 8 (h-2).
        Assert.Equal(new HashSet<DateOnly> { Dia(5), Dia(6), Dia(7), Dia(8) }, dias);
    }

    [Theory]
    [InlineData("alimentacao")]
    [InlineData("transporte_urbano")]
    [InlineData("lazer")]
    public void RN009_CategoriaNaoHospedagem_NaoComprova(string categoria)
    {
        var dias = Apurar(Item("d-1", 0, Dia(10), "Algo 3 diarias", categoria: categoria));

        Assert.Empty(dias);
    }

    [Fact]
    public void RN009_SemDespesas_ConjuntoVazio()
    {
        var dias = CalendarioViagem.ApurarDiasDeViagem([], new Dictionary<string, string>(), Julho);

        Assert.Empty(dias);
    }

    [Fact]
    public void RN009_CheckOutDepoisDoFimDoPeriodo_AindaConta()
    {
        // Check-in em 30/07 com 5 diárias, período até 31/07: 30/07 a 04/08.
        var dias = Apurar(Item("h-1", 0, Dia(30), "Hotel 5 diarias"));

        var esperado = new HashSet<DateOnly>
        {
            Dia(30), Dia(31), new(2026, 8, 1), new(2026, 8, 2), new(2026, 8, 3), new(2026, 8, 4),
        };
        Assert.Equal(esperado, dias);
    }

    [Fact]
    public void RN009_CheckInNosLimitesDoPeriodo_Comprova()
    {
        var noInicio = Apurar(Item("h-1", 0, Dia(1), "Hotel"));
        Assert.Equal(new HashSet<DateOnly> { Dia(1), Dia(2) }, noInicio);

        var noFim = Apurar(Item("h-2", 0, Dia(31), "Hotel"));
        Assert.Equal(new HashSet<DateOnly> { Dia(31), new(2026, 8, 1) }, noFim);
    }

    [Fact]
    public void RN009_CategoriaComAcentoECaixa_ReconhecidaComoHospedagem()
    {
        var dias = Apurar(Item("h-1", 0, Dia(10), "Hotel", categoria: "  Hospedagem "));

        Assert.Equal(new HashSet<DateOnly> { Dia(10), Dia(11) }, dias);
    }
}
