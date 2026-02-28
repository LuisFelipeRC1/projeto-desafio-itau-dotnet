public sealed record class Transacao
{
    public decimal Valor { get; }
    public DateTimeOffset DataHora { get; }

    public Transacao(decimal valor, DateTimeOffset dataHora)
    {
        Validar(valor, dataHora);

        Valor = valor;
        DataHora = dataHora;
    }

    private static void Validar(decimal valor, DateTimeOffset dataHora)
    {
        var agora = DateTimeOffset.UtcNow;

        if (valor < 0)
        {
            throw new ArgumentException("O valor da transacao nao pode ser negativo.");
        }

        if (dataHora == default)
        {
            throw new ArgumentException("A dataHora da transacao e obrigatoria.");
        }

        if (dataHora > agora)
        {
            throw new ArgumentException("A dataHora da transacao nao pode estar no futuro.");
        }
    }
}
