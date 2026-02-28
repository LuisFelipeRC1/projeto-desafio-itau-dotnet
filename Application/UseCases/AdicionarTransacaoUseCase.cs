public sealed class AdicionarTransacaoUseCase
{
    private readonly ITransacaoStore _transacaoStore;

    public AdicionarTransacaoUseCase(ITransacaoStore transacaoStore)
    {
        _transacaoStore = transacaoStore;
    }

    public void AdicionarTransacao(TransacaoRequest? request)
    {
        if (request is null || request.Valor is null || request.DataHora is null)
        {
            throw new ArgumentException("valor e dataHora sao obrigatorios.");
        }

        var transacao = new Transacao(request.Valor.Value, request.DataHora.Value);
        _transacaoStore.Adicionar(transacao);
    }
}
