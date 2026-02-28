using System;
using System.Linq;

public sealed class EstatisticaService
{
    private readonly ITransacaoStore _store;

    public EstatisticaService(ITransacaoStore store)
    {
        _store = store;
    }

    public EstatisticaResponse ObterUltimos60Segundos()
    {
        var limite = DateTimeOffset.UtcNow.AddSeconds(-60);

        var transacoes = _store
            .Todas()
            .Where(t => t.DataHora >= limite)
            .ToList();

        if (!transacoes.Any())
            return EstatisticaResponse.Vazio();

        return EstatisticaResponse.Criar(transacoes);
    }
}
