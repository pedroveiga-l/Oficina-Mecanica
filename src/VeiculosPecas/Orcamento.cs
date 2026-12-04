namespace OficinaMecanica;

public class Orcamento : IPagavel
{
    private Veiculo veiculo;
    private decimal margemPercentual;
    private List<Servico> servicos = new List<Servico>();

    public Orcamento(Veiculo veiculo, decimal margemPercentual)
    {
        if (veiculo == null)
        {
            throw new ArgumentException("O orçamento precisa de um veículo.");
        }
        this.veiculo = veiculo;
        MargemPercentual = margemPercentual;
    }

    public Veiculo Veiculo
    {
        get { return veiculo; }
    }

    public decimal MargemPercentual
    {
        get { return margemPercentual; }
        set
        {
            if (value < 0 || value > 50)
            {
                throw new ArgumentException("A margem do orçamento deve estar entre 0 e 50.");
            }
            margemPercentual = value;
        }
    }

    public IReadOnlyList<Servico> Servicos
    {
        get { return servicos; }
    }

    public void AdicionarServico(Servico servico)
    {
        if (servico == null)
        {
            throw new ArgumentException("O serviço não pode ser nulo.");
        }
        servicos.Add(servico);
    }

    public decimal CalcularTotal()
    {
        decimal soma = 0;
        foreach (Servico servico in servicos)
        {
            soma = soma + servico.CalcularValor();
        }
        return soma + soma * margemPercentual / 100;
    }

    public string Descrever()
    {
        string texto = "Orçamento para " + veiculo.Modelo + " (" + veiculo.Placa + ")";
        foreach (Servico servico in servicos)
        {
            texto = texto + Environment.NewLine + "  - " + servico.Descrever();
        }
        texto = texto + Environment.NewLine + "Margem: " + margemPercentual + "%";
        texto = texto + Environment.NewLine + "Total estimado: " + CalcularTotal().ToString("C2");
        return texto;
    }
}
