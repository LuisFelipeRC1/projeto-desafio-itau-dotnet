using System.Collections.Generic;
using System.Linq;

public sealed record EstatisticaResponse(
    long Count,
    decimal Sum,
    decimal Avg,
    decimal Min,
    decimal Max)
{
    public static EstatisticaResponse Vazio()
        => new(0, 0, 0, 0, 0);

    public static EstatisticaResponse Criar(IEnumerable<Transacao> transacoes)
    {
        var lista = transacoes.ToList();

        return new EstatisticaResponse(
            lista.Count,
            lista.Sum(t => t.Valor),
            lista.Average(t => t.Valor),
            lista.Min(t => t.Valor),
            lista.Max(t => t.Valor)
        );
    }
}
