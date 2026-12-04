namespace OficinaMecanica;

public class Mecanico : Funcionario
{
    private string especialidade;
    private decimal percentualComissao;
    private decimal totalServicosConcluidos;

    public Mecanico(string nome, string cpf, string telefone, decimal salarioBase, string especialidade, decimal percentualComissao)
        : base(nome, cpf, telefone, salarioBase)
    {
        Especialidade = especialidade;
        PercentualComissao = percentualComissao;
    }

    public string Especialidade
    {
        get { return especialidade; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A especialidade não pode ser vazia.");
            }
            especialidade = value.Trim();
        }
    }

    public decimal PercentualComissao
    {
        get { return percentualComissao; }
        set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentException("O percentual de comissão deve estar entre 0 e 100.");
            }
            percentualComissao = value;
        }
    }

    public decimal TotalServicosConcluidos
    {
        get { return totalServicosConcluidos; }
    }

    public void RegistrarServicoConcluido(decimal valor)
    {
        if (valor < 0)
        {
            throw new ArgumentException("O valor do serviço não pode ser negativo.");
        }
        totalServicosConcluidos = totalServicosConcluidos + valor;
    }

    public override decimal CalcularSalario()
    {
        return SalarioBase + totalServicosConcluidos * percentualComissao / 100;
    }

    public override string Descrever()
    {
        return "Mecânico: " + Nome + " | CPF: " + Cpf + " | Especialidade: " + Especialidade + " | Comissão: " + PercentualComissao + "%";
    }
}
