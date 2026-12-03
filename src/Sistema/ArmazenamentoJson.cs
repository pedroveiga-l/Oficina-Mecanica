using System.Text.Json;

namespace OficinaMecanica;

public static class ArmazenamentoJson
{
    public static void Salvar(Oficina oficina, string caminho)
    {
        DadosOficina dados = new DadosOficina();

        foreach (Cliente cliente in oficina.Clientes)
        {
            DadosCliente dadosCliente = new DadosCliente();
            dadosCliente.Nome = cliente.Nome;
            dadosCliente.Cpf = cliente.Cpf;
            dadosCliente.Telefone = cliente.Telefone;
            foreach (Veiculo veiculo in cliente.Veiculos)
            {
                DadosVeiculo dadosVeiculo = new DadosVeiculo();
                dadosVeiculo.Placa = veiculo.Placa;
                dadosVeiculo.Modelo = veiculo.Modelo;
                dadosVeiculo.Ano = veiculo.Ano;
                dadosVeiculo.Quilometragem = veiculo.Quilometragem;
                dadosCliente.Veiculos.Add(dadosVeiculo);
            }
            dados.Clientes.Add(dadosCliente);
        }

        foreach (Funcionario funcionario in oficina.Funcionarios)
        {
            DadosFuncionario dadosFuncionario = new DadosFuncionario();
            dadosFuncionario.Nome = funcionario.Nome;
            dadosFuncionario.Cpf = funcionario.Cpf;
            dadosFuncionario.Telefone = funcionario.Telefone;
            dadosFuncionario.SalarioBase = funcionario.SalarioBase;

            Mecanico mecanico = funcionario as Mecanico;
            Atendente atendente = funcionario as Atendente;
            if (mecanico != null)
            {
                dadosFuncionario.Tipo = "Mecanico";
                dadosFuncionario.Especialidade = mecanico.Especialidade;
                dadosFuncionario.PercentualComissao = mecanico.PercentualComissao;
            }
            else if (atendente != null)
            {
                dadosFuncionario.Tipo = "Atendente";
                dadosFuncionario.Bonus = atendente.Bonus;
            }
            dados.Funcionarios.Add(dadosFuncionario);
        }

        foreach (Peca peca in oficina.Pecas)
        {
            DadosPeca dadosPeca = new DadosPeca();
            dadosPeca.Nome = peca.Nome;
            dadosPeca.Preco = peca.Preco;
            dadosPeca.Quantidade = peca.Quantidade;
            dados.Pecas.Add(dadosPeca);
        }

        foreach (OrdemServico ordem in oficina.Ordens)
        {
            DadosOrdem dadosOrdem = new DadosOrdem();
            dadosOrdem.CpfCliente = ordem.Cliente.Cpf;
            dadosOrdem.Placa = ordem.Veiculo.Placa;
            dadosOrdem.CpfMecanico = ordem.Mecanico.Cpf;
            dadosOrdem.DataAbertura = ordem.DataAbertura;
            dadosOrdem.Status = ordem.Status.ToString();

            foreach (Servico servico in ordem.Servicos)
            {
                dadosOrdem.Servicos.Add(ConverterServico(servico));
            }

            foreach (Peca usada in ordem.Pecas)
            {
                DadosPecaUsada dadosUsada = new DadosPecaUsada();
                dadosUsada.Codigo = usada.Codigo;
                dadosUsada.Nome = usada.Nome;
                dadosUsada.Preco = usada.Preco;
                dadosUsada.Quantidade = usada.Quantidade;
                dadosOrdem.Pecas.Add(dadosUsada);
            }

            dados.Ordens.Add(dadosOrdem);
        }

        JsonSerializerOptions opcoes = new JsonSerializerOptions();
        opcoes.WriteIndented = true;
        string texto = JsonSerializer.Serialize(dados, opcoes);
        File.WriteAllText(caminho, texto);
    }

    public static Oficina Carregar(string caminho)
    {
        Oficina oficina = new Oficina();
        if (!File.Exists(caminho))
        {
            return oficina;
        }

        string texto = File.ReadAllText(caminho);
        DadosOficina dados = JsonSerializer.Deserialize<DadosOficina>(texto);
        if (dados == null)
        {
            return oficina;
        }

        foreach (DadosCliente dadosCliente in dados.Clientes)
        {
            oficina.CadastrarCliente(dadosCliente.Nome, dadosCliente.Cpf, dadosCliente.Telefone);
            foreach (DadosVeiculo dadosVeiculo in dadosCliente.Veiculos)
            {
                oficina.CadastrarVeiculo(dadosCliente.Cpf, dadosVeiculo.Placa, dadosVeiculo.Modelo, dadosVeiculo.Ano, dadosVeiculo.Quilometragem);
            }
        }

        foreach (DadosFuncionario dadosFuncionario in dados.Funcionarios)
        {
            if (dadosFuncionario.Tipo == "Mecanico")
            {
                oficina.CadastrarMecanico(dadosFuncionario.Nome, dadosFuncionario.Cpf, dadosFuncionario.Telefone, dadosFuncionario.SalarioBase, dadosFuncionario.Especialidade, dadosFuncionario.PercentualComissao);
            }
            else if (dadosFuncionario.Tipo == "Atendente")
            {
                oficina.CadastrarAtendente(dadosFuncionario.Nome, dadosFuncionario.Cpf, dadosFuncionario.Telefone, dadosFuncionario.SalarioBase, dadosFuncionario.Bonus);
            }
        }

        foreach (DadosPeca dadosPeca in dados.Pecas)
        {
            oficina.CadastrarPeca(dadosPeca.Nome, dadosPeca.Preco, dadosPeca.Quantidade);
        }

        foreach (DadosOrdem dadosOrdem in dados.Ordens)
        {
            OrdemServico ordem = oficina.AbrirOrdem(dadosOrdem.CpfCliente, dadosOrdem.Placa, dadosOrdem.CpfMecanico, dadosOrdem.DataAbertura);

            foreach (DadosServico dadosServico in dadosOrdem.Servicos)
            {
                ordem.AdicionarServico(CriarServico(dadosServico));
            }

            foreach (DadosPecaUsada dadosUsada in dadosOrdem.Pecas)
            {
                Peca usada = new Peca(dadosUsada.Codigo, dadosUsada.Nome, dadosUsada.Preco, dadosUsada.Quantidade);
                ordem.AdicionarPeca(usada);
            }

            if (dadosOrdem.Status == "EmAndamento")
            {
                ordem.Iniciar();
            }
            else if (dadosOrdem.Status == "Concluida")
            {
                ordem.Iniciar();
                ordem.Concluir();
            }
            else if (dadosOrdem.Status == "Cancelada")
            {
                ordem.Cancelar();
            }
        }

        return oficina;
    }

    private static DadosServico ConverterServico(Servico servico)
    {
        DadosServico dadosServico = new DadosServico();
        dadosServico.Descricao = servico.Descricao;
        dadosServico.ValorBase = servico.ValorBase;

        Revisao revisao = servico as Revisao;
        TrocaDeOleo trocaDeOleo = servico as TrocaDeOleo;
        Alinhamento alinhamento = servico as Alinhamento;

        if (revisao != null)
        {
            dadosServico.Tipo = "Revisao";
            dadosServico.Quilometragem = revisao.Quilometragem;
        }
        else if (trocaDeOleo != null)
        {
            dadosServico.Tipo = "TrocaDeOleo";
            dadosServico.Litros = trocaDeOleo.Litros;
            dadosServico.PrecoLitro = trocaDeOleo.PrecoLitro;
        }
        else if (alinhamento != null)
        {
            dadosServico.Tipo = "Alinhamento";
            dadosServico.VeiculoGrande = alinhamento.VeiculoGrande;
        }
        return dadosServico;
    }

    private static Servico CriarServico(DadosServico dadosServico)
    {
        if (dadosServico.Tipo == "Revisao")
        {
            return new Revisao(dadosServico.Descricao, dadosServico.ValorBase, dadosServico.Quilometragem);
        }
        if (dadosServico.Tipo == "TrocaDeOleo")
        {
            return new TrocaDeOleo(dadosServico.Descricao, dadosServico.ValorBase, dadosServico.Litros, dadosServico.PrecoLitro);
        }
        if (dadosServico.Tipo == "Alinhamento")
        {
            return new Alinhamento(dadosServico.Descricao, dadosServico.ValorBase, dadosServico.VeiculoGrande);
        }
        throw new InvalidOperationException("Tipo de serviço desconhecido no arquivo de dados.");
    }
}
