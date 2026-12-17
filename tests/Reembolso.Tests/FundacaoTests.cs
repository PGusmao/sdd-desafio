using System.Reflection;

namespace Reembolso.Tests;

public class FundacaoTests
{
    [Fact]
    public void Fumaca_ProjetosCarregam()
    {
        Assert.NotNull(Assembly.Load("Reembolso.Core"));
        Assert.NotNull(Assembly.Load("Reembolso.Cli"));
    }

    [Fact]
    public void Fronteira_CoreNaoReferenciaCli()
    {
        var referencias = Assembly.Load("Reembolso.Core")
            .GetReferencedAssemblies()
            .Select(a => a.Name);

        Assert.DoesNotContain("Reembolso.Cli", referencias);
    }
}
