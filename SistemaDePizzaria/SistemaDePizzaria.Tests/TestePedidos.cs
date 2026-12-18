using Xunit;

namespace SistemaDePizzaria.Tests;

public class TestePedidos
{
    [Fact]
    public void Test1()
    {
        var pedido1 = new Caixa(new PagamentoDinheiro());
        decimal resultado = pedido1.FecharPedido(45m, 5m);
        decimal esperado = 50m;

        Assert.Equal(esperado, resultado);
    }

    public void Test2()
    {
        var caixa = new Caixa(new PagamentoPix());
        decimal? cupom = 10m;
        decimal esperado = 36m;

        decimal resultado = caixa.FecharPedido(45m, 5m, cupom);

        Assert.Equal(esperado, resultado);

    }

    public void Test3()
    {
        var cardapio = new Dictionary<string, Pizza>();

        Assert.Throws<PizzaNaoEncontradaException>(() =>
            Program.BuscarPizza("P99", cardapio));
    }
}
