public sealed class DeletarTransacaoUseCase
{
    private readonly ITransacaoStore _transacaoStore;

    public DeletarTransacaoUseCase(ITransacaoStore transacaoStore)
    {
        _transacaoStore = transacaoStore;
    }

    public void DeletarTransacao()
    {
        _transacaoStore.Limpar();
    }
}
