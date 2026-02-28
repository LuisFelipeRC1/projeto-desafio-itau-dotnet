using System.Collections.Generic;

public interface ITransacaoStore
{
    void Adicionar(Transacao transacao);
    IEnumerable<Transacao> Todas();
    void Limpar();
}
