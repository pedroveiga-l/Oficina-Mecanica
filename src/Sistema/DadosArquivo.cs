namespace OficinaMecanica;

public class DadosVeiculo
{
    public string Placa { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int Ano { get; set; }
    public int Quilometragem { get; set; }
}

public class DadosCliente
{
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Telefone { get; set; } = "";
    public List<DadosVeiculo> Veiculos { get; set; } = new List<DadosVeiculo>();
}

public class DadosFuncionario
{
    public string Tipo { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Cpf { get; set; } = "";
    public string Telefone { get; set; } = "";
    public decimal SalarioBase { get; set; }
    public string Especialidade { get; set; } = "";
    public decimal PercentualComissao { get; set; }
    public decimal Bonus { get; set; }
}

public class DadosPeca
{
    public string Nome { get; set; } = "";
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
}

public class DadosPecaUsada
{
    public int Codigo { get; set; }
    public string Nome { get; set; } = "";
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
}

public class DadosServico
{
    public string Tipo { get; set; } = "";
    public string Descricao { get; set; } = "";
    public decimal ValorBase { get; set; }
    public int Quilometragem { get; set; }
    public decimal Litros { get; set; }
    public decimal PrecoLitro { get; set; }
    public bool VeiculoGrande { get; set; }
}

public class DadosOrdem
{
    public string CpfCliente { get; set; } = "";
    public string Placa { get; set; } = "";
    public string CpfMecanico { get; set; } = "";
    public DateTime DataAbertura { get; set; }
    public string Status { get; set; } = "";
    public List<DadosServico> Servicos { get; set; } = new List<DadosServico>();
    public List<DadosPecaUsada> Pecas { get; set; } = new List<DadosPecaUsada>();
}

public class DadosOficina
{
    public List<DadosCliente> Clientes { get; set; } = new List<DadosCliente>();
    public List<DadosFuncionario> Funcionarios { get; set; } = new List<DadosFuncionario>();
    public List<DadosPeca> Pecas { get; set; } = new List<DadosPeca>();
    public List<DadosOrdem> Ordens { get; set; } = new List<DadosOrdem>();
}
