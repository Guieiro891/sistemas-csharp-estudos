


using SistemaDePizzaria;

public interface IPagamento
{
    decimal CalcularTotal(decimal valorBase);
}

public record Pizza(string Nome, decimal Preco, string Tamanho);

public record Pedido(int Id, string Cliente, string Bairro);

public class PagamentoPix : IPagamento
{
    public decimal CalcularTotal(decimal valorBase)
    {
        return valorBase * 0.9m;
    }
}

public class PagamentoDinheiro : IPagamento
{
    public decimal CalcularTotal(decimal valorBase)
    {
        return valorBase;
    }
}
public class PagamentoCartao : IPagamento
{
    public decimal CalcularTotal(decimal valorBase)
    {
        return valorBase * 1.05m;
    }
}

public class Caixa
{
    private readonly IPagamento _pagamento;
    public Caixa(IPagamento pagamento)
    {
        _pagamento = pagamento;
    }

    public decimal FecharPedido(decimal valorPizza, decimal entrega)
    {
        var total = _pagamento.CalcularTotal(valorPizza + entrega);
        return total;
    }

    public decimal FecharPedido(decimal valorPizza, decimal taxaEntrega, decimal? cupom)
    {
        decimal total = valorPizza + taxaEntrega - (cupom ?? 0m);
        return _pagamento.CalcularTotal(total);
    }
}

public class PizzaNaoEncontradaException : Exception
{
    public PizzaNaoEncontradaException (string msg) : base(msg) { }
}

public class Program
{
    static void Main()
    {
        
        var cardapio = new Dictionary<string, Pizza>
        {
            {"P01", new Pizza ("Mussarela", 49m, "Grande" ) },
            {"P02", new Pizza("Calabresa", 45m, "Grande") },
            {"P03", new Pizza("Frango Catupiry", 52m, "Grande") },
            {"P04", new Pizza("Á moda da Casa", 60m, "Grande") },
            {"P05", new Pizza("Brocólis", 55m, "Grande") },
            {"P06", new Pizza("Napolitana", 47m, "Grande") },
            {"P07", new Pizza("4 Queijos", 60m, "Grande")},
            {"P08", new Pizza("Marguerita", 55m, "Grande")},
            {"P09", new Pizza("Portuguesa", 50m, "Grande")},
            {"P10", new Pizza("Alho Porô", 60m, "Grande")},
            {"P11", new Pizza ("Mussarela", 29m, "Média" ) },
            {"P12", new Pizza("Calabresa", 25m, "Média") },
            {"P13", new Pizza("Frango Catupiry", 25m, "Média") },
            {"P14", new Pizza("Á moda da Casa", 30m, "Média") },
            {"P15", new Pizza("Brocólis", 30m, "Média") },
            {"P16", new Pizza("Napolitana", 27m, "Média") },
            {"P17", new Pizza("4 Queijos", 30m, "Média")},
            {"P18", new Pizza("Marguerita", 25m, "Média")},
            {"P19", new Pizza("Portuguesa", 30m, "Média")},
            {"P20", new Pizza("Alho Porô", 30m, "Média")},
        };

        
        var filaDePedidos = new Queue<Pedido>();
        filaDePedidos.Enqueue(new Pedido(01, "Paulo", "Jd. São José"));
        filaDePedidos.Enqueue(new Pedido(02, "Laura", "Nova Poá"));

        Console.WriteLine("=== SISTEMA DE PEDIDOS ===");
        Console.WriteLine();

        foreach(var i in cardapio)
        {
            Console.WriteLine($" - Sabor: {i.Value.Nome} | Preço: {i.Value.Preco}");
        }

        Console.WriteLine();

        Console.WriteLine("=== COZINHA ===");
        Console.WriteLine();

        var pedidoEmPreparo = filaDePedidos.Dequeue();
        Console.WriteLine($" Preparando a pizza para {pedidoEmPreparo.Cliente} | Bairro: {pedidoEmPreparo.Bairro}");
        Console.WriteLine();

        Console.WriteLine("=== PIZZAS MÉDIAS ===");
        var pizzasMedia = cardapio.Values.Where(p => p.Tamanho == "Média" && p.Preco < 30m).ToList();
        Console.WriteLine();
        foreach(var m in pizzasMedia)
        {
            Console.WriteLine($" - As pizzas Médias são: {m.Nome}");
        }
        Console.WriteLine();

        decimal taxa = CalcularTaxaDeEntrega(pedidoEmPreparo.Bairro);
        Console.WriteLine($" Taxa de entrega para {pedidoEmPreparo.Bairro}: R$: {taxa:F2}");
        Console.WriteLine();

        var finalizandoPedido = new Caixa(new PagamentoPix());
        decimal valor = finalizandoPedido.FecharPedido(45m, taxa);
        Console.WriteLine($"Total a pagar no Pix: R$ {valor:F2}");
        Console.WriteLine();

        var novoPedido = new Caixa(new PagamentoDinheiro());
        decimal valor2 = novoPedido.FecharPedido(45m, taxa);
        Console.WriteLine($"Total a pagar no Dinheiro: R${valor2:F2}");
        Console.WriteLine();

        try
        {
            var pizzaInvalida = BuscarPizza("P99", cardapio);
            Console.WriteLine("Achou: " + pizzaInvalida.Nome);
        }
        catch (PizzaNaoEncontradaException ex)
        {
            Console.WriteLine("Erro do Sistema: " + ex.Message);
        }

        Console.WriteLine();

        decimal? cupomDesconto = 10m;
        decimal valorComCupom = finalizandoPedido.FecharPedido(45m, taxa, cupomDesconto);
        Console.WriteLine($"Total a pagar no Pix com Cupom: R$: {valorComCupom:F2}");

        static void NotificarCliente(Pedido pedido, Action<string> canalDeNotificacao)
        {
            string mensagem = $"Olá {pedido.Cliente}, sua pizza do pedido {pedido.Id} está pronta!" ;
            canalDeNotificacao(mensagem);
        }

        NotificarCliente(pedidoEmPreparo, msg => Console.WriteLine("📱 WhatsApp: " + msg));

        using (var db = new PizzariaDbContext())
        {
            db.Database.EnsureCreated();

            var pedidoParaSalvar = new PedidoSalvo
            {
                Cliente = pedidoEmPreparo.Cliente,
                Bairro = pedidoEmPreparo.Bairro,
                Total = valorComCupom
            };

            db.Pedidos.Add(pedidoParaSalvar);
            db.SaveChanges();


            var pedidosDoBanco = db.Pedidos.ToList();

            Console.WriteLine("\n=== PEDIDOS SALVOS NO BANCO ===");
            foreach (var p in pedidosDoBanco)
            {
                Console.WriteLine($"ID: {p.Id} | Cliente: {p.Cliente} | Bairro: {p.Bairro} | Total: R$ {p.Total:F2}");
            }


            var pedidoAlterar = db.Pedidos.FirstOrDefault(p => p.Id == 1);
            if(pedidoAlterar != null)
            {
                pedidoAlterar.Bairro = "Centro";
                pedidoAlterar.Total = 50m;
                db.SaveChanges();
            }

            var pedidoRemover = db.Pedidos.FirstOrDefault(p => p.Id == 2);
            if(pedidoRemover != null)
            {
                db.Pedidos.Remove(pedidoRemover);
                db.SaveChanges();
            }


            var pedidoRemover2 = db.Pedidos.FirstOrDefault(p => p.Id == 3);
            if (pedidoRemover2 != null)
            {
                db.Pedidos.Remove(pedidoRemover2);
                db.SaveChanges();
            }
            var pedidosAtualizados = db.Pedidos.ToList();
            Console.WriteLine("\n=== APÓS UPDATE E DELETE ===");
            foreach(var p in pedidosAtualizados)
            {
                Console.WriteLine($"ID: {p.Id} | Cliente: {p.Cliente} | Bairro: {p.Bairro} | Total: R$ {p.Total:F2}");
            }
            Console.ReadKey();
        }
    }

    public static decimal CalcularTaxaDeEntrega(string bairro)
    {
        return bairro switch
        {
            "Jd. São José" => 5m,
            "Nova Poá" => 8m,
            "Centro" => 0m,
            _ => 12m
        };
    }

    public static Pizza BuscarPizza(string codigo, Dictionary<string, Pizza> cardapio)
    {
        if (cardapio.TryGetValue(codigo, out Pizza pizzaEncontrada))
        {
            return pizzaEncontrada;
        }

        throw new PizzaNaoEncontradaException($"A pizza de código {codigo} não existe no cardápio.");
    }

   
}