using System.Collections.Concurrent;
using System.Collections.Generic;

public sealed class TransacaoStore : ITransacaoStore
{
    private readonly ConcurrentQueue<Transacao> _transactions = new();

    public void Adicionar(Transacao transacao)
        => _transactions.Enqueue(transacao);

    public IEnumerable<Transacao> Todas()
        => _transactions;

    public void Limpar()
    {
        _transactions.Clear();
    }
}
