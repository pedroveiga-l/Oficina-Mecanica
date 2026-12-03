namespace OficinaMecanica;

public class OrdemServico : IPagavel
{
    private int numero;
    private Cliente cliente;
    private Veiculo veiculo;
    private Mecanico mecanico;
    private DateTime dataAbertura;
    private StatusOrdem status;
    private List<Servico> servicos = new List<Servico>();
    private List<Peca> pecas = new List<Peca>();

    public OrdemServico(int numero, Cliente cliente, Veiculo veiculo, Mecanico mecanico, DateTime dataAbertura)
    {
        if (numero <= 0)
        {
            throw new ArgumentException("O número da ordem deve ser maior que zero.");
        }
        if (cliente == null || veiculo == null || mecanico == null)
        {
            throw new ArgumentException("A ordem precisa de cliente, veículo e mecânico.");
        }
        this.numero = numero;
        this.cliente = cliente;
        this.veiculo = veiculo;
        this.mecanico = mecanico;
        this.dataAbertura = dataAbertura;
        this.status = StatusOrdem.Aberta;
    }

    public int Numero
    {
        get { return numero; }
    }

    public Cliente Cliente
    {
        get { return cliente; }
    }

    public Veiculo Veiculo
    {
        get { return veiculo; }
    }

    public Mecanico Mecanico
    {
        get { return mecanico; }
    }

    public DateTime DataAbertura
    {
        get { return dataAbertura; }
    }

    public StatusOrdem Status
    {
        get { return status; }
    }

    public IReadOnlyList<Servico> Servicos
    {
        get { return servicos; }
    }

    public IReadOnlyList<Peca> Pecas
    {
        get { return pecas; }
    }

    public bool EstaFechada()
    {
        return status == StatusOrdem.Concluida || status == StatusOrdem.Cancelada;
    }

    public void AdicionarServico(Servico servico)
    {
        if (servico == null)
        {
            throw new ArgumentException("O serviço não pode ser nulo.");
        }
        if (EstaFechada())
        {
            throw new InvalidOperationException("Uma ordem fechada não aceita novos serviços.");
        }
        servicos.Add(servico);
    }

    public void AdicionarPeca(Peca peca)
    {
        if (peca == null)
        {
            throw new ArgumentException("A peça não pode ser nula.");
        }
        if (EstaFechada())
        {
            throw new InvalidOperationException("Uma ordem fechada não aceita novas peças.");
        }
        pecas.Add(peca);
    }

    public void Iniciar()
    {
        if (status != StatusOrdem.Aberta)
        {
            throw new InvalidOperationException("Só é possível iniciar uma ordem que está aberta.");
        }
        status = StatusOrdem.EmAndamento;
    }

    public void Concluir()
    {
        if (status != StatusOrdem.EmAndamento)
        {
            throw new InvalidOperationException("Só é possível concluir uma ordem que está em andamento.");
        }
        if (servicos.Count == 0)
        {
            throw new InvalidOperationException("A ordem precisa ter ao menos um serviço para ser concluída.");
        }
        status = StatusOrdem.Concluida;
        mecanico.RegistrarServicoConcluido(CalcularTotalServicos());
    }

    public void Cancelar()
    {
        if (EstaFechada())
        {
            throw new InvalidOperationException("Uma ordem fechada não pode ser cancelada.");
        }
        status = StatusOrdem.Cancelada;
    }

    public decimal CalcularTotalServicos()
    {
        decimal soma = 0;
        foreach (Servico servico in servicos)
        {
            soma = soma + servico.CalcularValor();
        }
        return soma;
    }

    public decimal CalcularTotalPecas()
    {
        decimal soma = 0;
        foreach (Peca peca in pecas)
        {
            soma = soma + peca.CalcularSubtotal();
        }
        return soma;
    }

    public decimal CalcularTotal()
    {
        return CalcularTotalServicos() + CalcularTotalPecas();
    }
}
