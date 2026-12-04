namespace OficinaMecanica;

public abstract class Funcionario : Pessoa
{
    private decimal salarioBase;

    protected Funcionario(string nome, string cpf, string telefone, decimal salarioBase)
        : base(nome, cpf, telefone)
    {
        SalarioBase = salarioBase;
    }

    public decimal SalarioBase
    {
        get { return salarioBase; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("O salário base deve ser maior que zero.");
            }
            salarioBase = value;
        }
    }

    public abstract decimal CalcularSalario();
}
