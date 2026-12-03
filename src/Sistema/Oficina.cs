namespace OficinaMecanica;

public class Oficina
{
    private List<Cliente> clientes = new List<Cliente>();
    private List<Funcionario> funcionarios = new List<Funcionario>();
    private List<Peca> pecas = new List<Peca>();
    private List<OrdemServico> ordens = new List<OrdemServico>();

    public IReadOnlyList<Cliente> Clientes
    {
        get { return clientes; }
    }

    public IReadOnlyList<Funcionario> Funcionarios
    {
        get { return funcionarios; }
    }

    public IReadOnlyList<Peca> Pecas
    {
        get { return pecas; }
    }

    public IReadOnlyList<OrdemServico> Ordens
    {
        get { return ordens; }
    }

    public Cliente CadastrarCliente(string nome, string cpf, string telefone)
    {
        Cliente cliente = new Cliente(nome, cpf, telefone);
        if (BuscarCliente(cliente.Cpf) != null)
        {
            throw new InvalidOperationException("Já existe um cliente com esse CPF.");
        }
        clientes.Add(cliente);
        return cliente;
    }

    public Cliente BuscarCliente(string cpf)
    {
        if (cpf == null)
        {
            return null;
        }
        foreach (Cliente cliente in clientes)
        {
            if (cliente.Cpf == cpf.Trim())
            {
                return cliente;
            }
        }
        return null;
    }

    public Veiculo CadastrarVeiculo(string cpfCliente, string placa, string modelo, int ano, int quilometragem)
    {
        Cliente cliente = BuscarCliente(cpfCliente);
        if (cliente == null)
        {
            throw new InvalidOperationException("Cliente não encontrado.");
        }
        Veiculo veiculo = new Veiculo(placa, modelo, ano, quilometragem);
        if (BuscarVeiculo(veiculo.Placa) != null)
        {
            throw new InvalidOperationException("Já existe um veículo cadastrado com essa placa.");
        }
        cliente.AdicionarVeiculo(veiculo);
        return veiculo;
    }

    public Veiculo BuscarVeiculo(string placa)
    {
        foreach (Cliente cliente in clientes)
        {
            Veiculo veiculo = cliente.BuscarVeiculo(placa);
            if (veiculo != null)
            {
                return veiculo;
            }
        }
        return null;
    }

    public void AtualizarQuilometragem(string placa, int novaQuilometragem)
    {
        Veiculo veiculo = BuscarVeiculo(placa);
        if (veiculo == null)
        {
            throw new InvalidOperationException("Veículo não encontrado.");
        }
        veiculo.Quilometragem = novaQuilometragem;
    }

    public Mecanico CadastrarMecanico(string nome, string cpf, string telefone, decimal salarioBase, string especialidade, decimal percentualComissao)
    {
        Mecanico mecanico = new Mecanico(nome, cpf, telefone, salarioBase, especialidade, percentualComissao);
        if (BuscarFuncionario(mecanico.Cpf) != null)
        {
            throw new InvalidOperationException("Já existe um funcionário com esse CPF.");
        }
        funcionarios.Add(mecanico);
        return mecanico;
    }

    public Atendente CadastrarAtendente(string nome, string cpf, string telefone, decimal salarioBase, decimal bonus)
    {
        Atendente atendente = new Atendente(nome, cpf, telefone, salarioBase, bonus);
        if (BuscarFuncionario(atendente.Cpf) != null)
        {
            throw new InvalidOperationException("Já existe um funcionário com esse CPF.");
        }
        funcionarios.Add(atendente);
        return atendente;
    }

    public Funcionario BuscarFuncionario(string cpf)
    {
        if (cpf == null)
        {
            return null;
        }
        foreach (Funcionario funcionario in funcionarios)
        {
            if (funcionario.Cpf == cpf.Trim())
            {
                return funcionario;
            }
        }
        return null;
    }

    public Mecanico BuscarMecanico(string cpf)
    {
        Funcionario funcionario = BuscarFuncionario(cpf);
        return funcionario as Mecanico;
    }

    public decimal CalcularFolhaSalarial()
    {
        decimal total = 0;
        foreach (Funcionario funcionario in funcionarios)
        {
            total = total + funcionario.CalcularSalario();
        }
        return total;
    }

    public Peca CadastrarPeca(string nome, decimal preco, int quantidade)
    {
        Peca peca = new Peca(pecas.Count + 1, nome, preco, quantidade);
        pecas.Add(peca);
        return peca;
    }

    public Peca BuscarPeca(int codigo)
    {
        foreach (Peca peca in pecas)
        {
            if (peca.Codigo == codigo)
            {
                return peca;
            }
        }
        return null;
    }

    public void ReporEstoque(int codigo, int quantidade)
    {
        Peca peca = BuscarPeca(codigo);
        if (peca == null)
        {
            throw new InvalidOperationException("Peça não encontrada.");
        }
        peca.AdicionarAoEstoque(quantidade);
    }

    public OrdemServico AbrirOrdem(string cpfCliente, string placa, string cpfMecanico, DateTime dataAbertura)
    {
        Cliente cliente = BuscarCliente(cpfCliente);
        if (cliente == null)
        {
            throw new InvalidOperationException("Cliente não encontrado.");
        }
        Veiculo veiculo = cliente.BuscarVeiculo(placa);
        if (veiculo == null)
        {
            throw new InvalidOperationException("Esse veículo não pertence ao cliente informado.");
        }
        Mecanico mecanico = BuscarMecanico(cpfMecanico);
        if (mecanico == null)
        {
            throw new InvalidOperationException("Mecânico não encontrado.");
        }
        OrdemServico ordem = new OrdemServico(ordens.Count + 1, cliente, veiculo, mecanico, dataAbertura);
        ordens.Add(ordem);
        return ordem;
    }

    public OrdemServico BuscarOrdem(int numero)
    {
        foreach (OrdemServico ordem in ordens)
        {
            if (ordem.Numero == numero)
            {
                return ordem;
            }
        }
        return null;
    }

    public void LancarServico(int numeroOrdem, Servico servico)
    {
        OrdemServico ordem = ObterOrdem(numeroOrdem);
        ordem.AdicionarServico(servico);
    }

    public void LancarPeca(int numeroOrdem, int codigoPeca, int quantidade)
    {
        if (quantidade <= 0)
        {
            throw new ArgumentException("A quantidade deve ser maior que zero.");
        }
        OrdemServico ordem = ObterOrdem(numeroOrdem);
        Peca estoque = BuscarPeca(codigoPeca);
        if (estoque == null)
        {
            throw new InvalidOperationException("Peça não encontrada.");
        }
        if (ordem.EstaFechada())
        {
            throw new InvalidOperationException("Uma ordem fechada não aceita novas peças.");
        }
        estoque.RetirarDoEstoque(quantidade);
        Peca usada = new Peca(estoque.Codigo, estoque.Nome, estoque.Preco, quantidade);
        ordem.AdicionarPeca(usada);
    }

    public void IniciarOrdem(int numeroOrdem)
    {
        OrdemServico ordem = ObterOrdem(numeroOrdem);
        ordem.Iniciar();
    }

    public void ConcluirOrdem(int numeroOrdem)
    {
        OrdemServico ordem = ObterOrdem(numeroOrdem);
        ordem.Concluir();
    }

    public void CancelarOrdem(int numeroOrdem)
    {
        OrdemServico ordem = ObterOrdem(numeroOrdem);
        ordem.Cancelar();
        foreach (Peca usada in ordem.Pecas)
        {
            Peca estoque = BuscarPeca(usada.Codigo);
            if (estoque != null)
            {
                estoque.AdicionarAoEstoque(usada.Quantidade);
            }
        }
    }

    public List<OrdemServico> HistoricoPorVeiculo(string placa)
    {
        List<OrdemServico> historico = new List<OrdemServico>();
        foreach (OrdemServico ordem in ordens)
        {
            if (ordem.Veiculo.TemPlaca(placa))
            {
                historico.Add(ordem);
            }
        }
        return historico;
    }

    private OrdemServico ObterOrdem(int numero)
    {
        OrdemServico ordem = BuscarOrdem(numero);
        if (ordem == null)
        {
            throw new InvalidOperationException("Ordem de serviço não encontrada.");
        }
        return ordem;
    }
}
