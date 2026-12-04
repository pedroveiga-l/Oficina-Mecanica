namespace OficinaMecanica;

public class Cliente : Pessoa
{
    private List<Veiculo> veiculos = new List<Veiculo>();

    public Cliente(string nome, string cpf, string telefone) : base(nome, cpf, telefone)
    {
    }

    public IReadOnlyList<Veiculo> Veiculos
    {
        get { return veiculos; }
    }

    public void AdicionarVeiculo(Veiculo veiculo)
    {
        if (veiculo == null)
        {
            throw new ArgumentException("O veículo não pode ser nulo.");
        }
        if (BuscarVeiculo(veiculo.Placa) != null)
        {
            throw new InvalidOperationException("Este cliente já possui um veículo com essa placa.");
        }
        veiculos.Add(veiculo);
    }

    public Veiculo BuscarVeiculo(string placa)
    {
        foreach (Veiculo veiculo in veiculos)
        {
            if (veiculo.TemPlaca(placa))
            {
                return veiculo;
            }
        }
        return null;
    }

    public override string Descrever()
    {
        return "Cliente: " + Nome + " | CPF: " + Cpf + " | Telefone: " + Telefone + " | Veículos: " + veiculos.Count;
    }
}
