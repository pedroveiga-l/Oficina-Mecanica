namespace OficinaMecanica;

public class Atendente : Funcionario
{
    private decimal bonus;

    public Atendente(string nome, string cpf, string telefone, decimal salarioBase, decimal bonus)
        : base(nome, cpf, telefone, salarioBase)
    {
        Bonus = bonus;
    }

    public decimal Bonus
    {
        get { return bonus; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("O bônus não pode ser negativo.");
            }
            bonus = value;
        }
    }

    public override decimal CalcularSalario()
    {
        return SalarioBase + bonus;
    }

    public override string Descrever()
    {
        return "Atendente: " + Nome + " | CPF: " + Cpf + " | Bônus: " + Bonus.ToString("C2");
    }
}
