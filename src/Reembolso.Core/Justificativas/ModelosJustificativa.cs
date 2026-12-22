namespace Reembolso.Core.Justificativas;

/// <summary>
/// Um método por modelo da spec 4.3. Recebe os valores já calculados pela regra e devolve o texto
/// exato; nenhuma regra escreve frase por conta própria.
/// </summary>
public static class ModelosJustificativa
{
    // DENTRO_DO_LIMITE

    public static string DentroDoLimiteDiario(string categoria, decimal limite, bool emViagem, decimal percentual) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem, percentual)}; valor dentro do limite.";

    public static string DentroDoLimiteHospedagem(decimal limite, int diarias, decimal limitePorDiaria) =>
        $"Limite de hospedagem é {Formato.Dinheiro(limite)} ({Formato.Diarias(diarias)} × {Formato.Dinheiro(limitePorDiaria)}); valor dentro do limite.";

    // LIMITE_EXCEDIDO

    public static string LimiteExcedidoDiario(
        string categoria, decimal limite, bool emViagem, decimal percentual, decimal excedente) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem, percentual)}; excedente de {Formato.Dinheiro(excedente)} cortado.";

    /// <summary>Variação usada quando itens anteriores do dia já consumiram parte do limite.</summary>
    public static string LimiteExcedidoDiarioComConsumo(
        string categoria,
        decimal limite,
        bool emViagem,
        decimal percentual,
        decimal restante,
        IReadOnlyList<string> idsAnteriores,
        decimal excedente) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem, percentual)}; restavam {Formato.Dinheiro(restante)} após {Formato.Ids(idsAnteriores)}; excedente de {Formato.Dinheiro(excedente)} cortado.";

    public static string LimiteExcedidoHospedagem(
        decimal limite, int diarias, decimal limitePorDiaria, decimal excedente) =>
        $"Limite de hospedagem é {Formato.Dinheiro(limite)} ({Formato.Diarias(diarias)} × {Formato.Dinheiro(limitePorDiaria)}); excedente de {Formato.Dinheiro(excedente)} cortado.";

    // LIMITE_ESGOTADO

    public static string LimiteEsgotado(
        string categoria, decimal limite, bool emViagem, decimal percentual, IReadOnlyList<string> ids) =>
        $"Limite diário de {Rotulo(categoria)} é {LimiteTxt(limite, emViagem, percentual)} e já foi consumido por {Formato.Ids(ids)}.";

    // Recusas e ignorados

    public static string SemNotaFiscal(decimal valor, decimal pisoNotaFiscal) =>
        $"Despesa de {Formato.Dinheiro(valor)} excede {Formato.Dinheiro(pisoNotaFiscal)} e exige nota fiscal, que não foi informada.";

    public static string DiariasInvalidas() =>
        "Quantidade de diárias inválida na descrição; hospedagem recusada.";

    public static string Duplicata(string idMantida) =>
        $"Duplicata de {idMantida}: mesma data, categoria, fornecedor e valor.";

    public static string CategoriaNaoReembolsavel(string categoriaPadronizada) =>
        $"Categoria '{categoriaPadronizada}' não é coberta pela política de reembolso.";

    public static string CategoriaComLimiteZero(string categoriaPadronizada) =>
        $"Categoria '{categoriaPadronizada}' tem limite zero na política aplicada; não é reembolsável.";

    public static string MoedaSemTaxa(string moeda, DateOnly data) =>
        $"Sem taxa de câmbio para {moeda.ToUpperInvariant()} em {Formato.Data(data)} ou em data anterior; despesa recusada.";

    public static string LancamentoForaDaPoliticaVigente(DateOnly data, DateOnly vigencia) =>
        $"Data {Formato.Data(data)} anterior à vigência da política ({Formato.Data(vigencia)}); despesa recusada.";

    public static string ForaDoPeriodo(DateOnly data, DateOnly inicio, DateOnly fim) =>
        $"Data {Formato.Data(data)} fora do período de {Formato.Data(inicio)} a {Formato.Data(fim)}.";

    public static string ValorNaoPositivo(decimal valor) =>
        $"Valor de {Formato.Dinheiro(valor)} não é positivo; despesa ignorada.";

    /// <summary>
    /// <c>{rotulo}</c> (spec 4.3): nomes com acento para as categorias conhecidas; outra categoria,
    /// o nome com <c>_</c> trocado por espaço.
    /// </summary>
    private static string Rotulo(string categoriaPadronizada) => categoriaPadronizada switch
    {
        "alimentacao" => "alimentação",
        "transporte_urbano" => "transporte urbano",
        "representacao" => "representação",
        _ => categoriaPadronizada.Replace('_', ' '),
    };

    private static string LimiteTxt(decimal limite, bool emViagem, decimal percentual) =>
        emViagem && percentual > 0m
            ? $"{Formato.Dinheiro(limite)} (ampliado em {Formato.Percentual(percentual)}% por viagem)"
            : Formato.Dinheiro(limite);
}
