namespace Reembolso.Core.Justificativas;

/// <summary>
/// Um método por modelo da spec 4.3. Recebe os valores já calculados pela regra e devolve o texto
/// exato; nenhuma regra escreve frase por conta própria.
/// </summary>
public static class ModelosJustificativa
{
    // DENTRO_DO_LIMITE

    public static string DentroDoLimiteDiario(CategoriaPolitica categoria, decimal limite, bool emViagem) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem)}; valor dentro do limite.";

    public static string DentroDoLimiteHospedagem(decimal limite, int diarias, decimal limitePorDiaria) =>
        $"Limite de hospedagem é {Formato.Dinheiro(limite)} ({Formato.Diarias(diarias)} × {Formato.Dinheiro(limitePorDiaria)}); valor dentro do limite.";

    // LIMITE_EXCEDIDO

    public static string LimiteExcedidoDiario(
        CategoriaPolitica categoria, decimal limite, bool emViagem, decimal excedente) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem)}; excedente de {Formato.Dinheiro(excedente)} cortado.";

    /// <summary>Variação usada quando itens anteriores do dia já consumiram parte do limite.</summary>
    public static string LimiteExcedidoDiarioComConsumo(
        CategoriaPolitica categoria,
        decimal limite,
        bool emViagem,
        decimal restante,
        IReadOnlyList<string> idsAnteriores,
        decimal excedente) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem)}; restavam {Formato.Dinheiro(restante)} após {Formato.Ids(idsAnteriores)}; excedente de {Formato.Dinheiro(excedente)} cortado.";

    public static string LimiteExcedidoHospedagem(
        decimal limite, int diarias, decimal limitePorDiaria, decimal excedente) =>
        $"Limite de hospedagem é {Formato.Dinheiro(limite)} ({Formato.Diarias(diarias)} × {Formato.Dinheiro(limitePorDiaria)}); excedente de {Formato.Dinheiro(excedente)} cortado.";

    // LIMITE_ESGOTADO

    public static string LimiteEsgotado(
        CategoriaPolitica categoria, decimal limite, bool emViagem, IReadOnlyList<string> ids) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem)} e já foi consumido por {Formato.Ids(ids)}.";

    // Recusas e ignorados

    public static string SemNotaFiscal(decimal valor, decimal pisoNotaFiscal) =>
        $"Despesa de {Formato.Dinheiro(valor)} excede {Formato.Dinheiro(pisoNotaFiscal)} e exige nota fiscal, que não foi informada.";

    public static string DiariasInvalidas() =>
        "Quantidade de diárias inválida na descrição; hospedagem recusada.";

    public static string Duplicata(string idMantida) =>
        $"Duplicata de {idMantida}: mesma data, categoria, fornecedor e valor.";

    public static string CategoriaNaoReembolsavel(string categoriaPadronizada) =>
        $"Categoria '{categoriaPadronizada}' não é coberta pela política de reembolso.";

    public static string ForaDoPeriodo(DateOnly data, DateOnly inicio, DateOnly fim) =>
        $"Data {Formato.Data(data)} fora do período de {Formato.Data(inicio)} a {Formato.Data(fim)}.";

    public static string ValorNaoPositivo(decimal valor) =>
        $"Valor de {Formato.Dinheiro(valor)} não é positivo; despesa ignorada.";

    private static string Rotulo(CategoriaPolitica categoria) => categoria switch
    {
        CategoriaPolitica.Alimentacao => "alimentação",
        CategoriaPolitica.TransporteUrbano => "transporte urbano",
        _ => throw new ArgumentOutOfRangeException(
            nameof(categoria), categoria, "A categoria não tem limite diário."),
    };

    private static string LimiteTxt(decimal limite, bool emViagem) =>
        emViagem
            ? $"{Formato.Dinheiro(limite)} (ampliado em 50% por viagem)"
            : Formato.Dinheiro(limite);
}
