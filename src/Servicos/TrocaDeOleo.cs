namespace OficinaMecanica;

public class TrocaDeOleo : Servico
{
    private decimal litros;
    private decimal precoLitro;

    public TrocaDeOleo(string descricao, decimal valorBase, decimal litros, decimal precoLitro)
        : base(descricao, valorBase)
    {
        Litros = litros;
        PrecoLitro = precoLitro;
    }

    public decimal Litros
    {
        get { return litros; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("A quantidade de litros deve ser maior que zero.");
            }
            litros = value;
        }
    }

    public decimal PrecoLitro
    {
        get { return precoLitro; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("O preço do litro deve ser maior que zero.");
            }
            precoLitro = value;
        }
    }

    public override decimal CalcularValor()
    {
        return ValorBase + litros * precoLitro;
    }
}
