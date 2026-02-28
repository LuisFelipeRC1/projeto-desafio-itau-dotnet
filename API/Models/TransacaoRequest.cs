using System;

public sealed class TransacaoRequest
{
    public decimal? Valor { get; set; }
    public DateTimeOffset? DataHora { get; set; }
}
