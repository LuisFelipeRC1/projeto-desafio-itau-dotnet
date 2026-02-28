using System.Collections.Generic;
using System.Linq;

public sealed class Estatistica
{
    public decimal Soma { get; private set; }
    public decimal Media { get; private set; }
    public decimal Minimo { get; private set; }
    public decimal Maximo { get; private set; }
    public long Contagem { get; private set; }

    public void CalcularEstatisticas(IEnumerable<Transacao> transacoes)
    {
        var lista = transacoes.ToList();

        if (lista.Count == 0)
        {
            Soma = 0;
            Media = 0;
            Minimo = 0;
            Maximo = 0;
            Contagem = 0;
            return;
        }

        Soma = lista.Sum(t => t.Valor);
        Media = lista.Average(t => t.Valor);
        Minimo = lista.Min(t => t.Valor);
        Maximo = lista.Max(t => t.Valor);
        Contagem = lista.Count;
    }
}
