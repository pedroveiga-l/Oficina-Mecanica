namespace OficinaMecanica;

public abstract class Servico
{
    private string descricao;
    private decimal valorBase;

    protected Servico(string descricao, decimal valorBase)
    {
        Descricao = descricao;
        ValorBase = valorBase;
    }

    public string Descricao
    {
        get { return descricao; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A descrição do serviço não pode ser vazia.");
            }
            descricao = value.Trim();
        }
    }

    public decimal ValorBase
    {
        get { return valorBase; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("O valor base do serviço deve ser maior que zero.");
            }
            valorBase = value;
        }
    }

    public abstract decimal CalcularValor();

    public string Descrever()
    {
        return Descricao + " - " + CalcularValor().ToString("C2");
    }
}
