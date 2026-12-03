using System.Globalization;
using System.Text;

namespace OficinaMecanica;

public class Program
{
    private const string ArquivoDados = "dados_oficina.json";
    private const decimal ValorBaseRevisao = 200m;
    private const decimal ValorBaseTrocaDeOleo = 60m;
    private const decimal ValorBaseAlinhamento = 90m;
    private const decimal MargemOrcamento = 10m;

    private static Oficina oficina = new Oficina();

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

        CarregarDados();
        ExecutarMenu();
    }

    private static void CarregarDados()
    {
        try
        {
            oficina = ArmazenamentoJson.Carregar(ArquivoDados);
            if (File.Exists(ArquivoDados))
            {
                Console.WriteLine("Dados carregados do arquivo " + ArquivoDados + ".");
            }
        }
        catch (Exception ex)
        {
            if (File.Exists(ArquivoDados))
            {
                File.Copy(ArquivoDados, ArquivoDados + ".bak", true);
            }
            oficina = new Oficina();
            Console.WriteLine("Não foi possível ler o arquivo de dados: " + ex.Message);
            Console.WriteLine("Uma cópia foi salva em " + ArquivoDados + ".bak e o sistema iniciou vazio.");
        }
    }

    private static void SalvarDados()
    {
        try
        {
            ArmazenamentoJson.Salvar(oficina, ArquivoDados);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Não foi possível salvar os dados: " + ex.Message);
        }
    }

    private static void ExecutarMenu()
    {
        bool continuar = true;
        while (continuar)
        {
            MostrarMenu();
            int opcao = LerInteiro("Escolha uma opção: ");
            if (opcao == 0)
            {
                continuar = false;
            }
            else
            {
                ExecutarOpcao(opcao);
            }
        }
        SalvarDados();
        Console.WriteLine("Dados salvos. Até logo!");
    }

    private static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========== OFICINA MECÂNICA ==========");
        Console.WriteLine("--- Cadastros ---");
        Console.WriteLine(" 1 - Cadastrar cliente");
        Console.WriteLine(" 2 - Cadastrar veículo");
        Console.WriteLine(" 3 - Cadastrar mecânico");
        Console.WriteLine(" 4 - Cadastrar atendente");
        Console.WriteLine(" 5 - Cadastrar peça");
        Console.WriteLine(" 6 - Repor estoque de peça");
        Console.WriteLine(" 7 - Atualizar quilometragem do veículo");
        Console.WriteLine("--- Ordens de serviço ---");
        Console.WriteLine(" 8 - Abrir ordem de serviço");
        Console.WriteLine(" 9 - Lançar serviço na ordem");
        Console.WriteLine("10 - Lançar peça na ordem");
        Console.WriteLine("11 - Iniciar ordem");
        Console.WriteLine("12 - Concluir ordem");
        Console.WriteLine("13 - Cancelar ordem");
        Console.WriteLine("--- Consultas ---");
        Console.WriteLine("14 - Consultar ordem");
        Console.WriteLine("15 - Histórico por veículo");
        Console.WriteLine("16 - Listar clientes e veículos");
        Console.WriteLine("17 - Listar funcionários");
        Console.WriteLine("18 - Listar peças");
        Console.WriteLine("19 - Folha salarial");
        Console.WriteLine("--- Outros ---");
        Console.WriteLine("20 - Gerar orçamento");
        Console.WriteLine("21 - Carregar dados de demonstração");
        Console.WriteLine(" 0 - Sair");
    }

    private static void ExecutarOpcao(int opcao)
    {
        try
        {
            switch (opcao)
            {
                case 1: CadastrarCliente(); break;
                case 2: CadastrarVeiculo(); break;
                case 3: CadastrarMecanico(); break;
                case 4: CadastrarAtendente(); break;
                case 5: CadastrarPeca(); break;
                case 6: ReporEstoque(); break;
                case 7: AtualizarQuilometragem(); break;
                case 8: AbrirOrdem(); break;
                case 9: LancarServicoNaOrdem(); break;
                case 10: LancarPecaNaOrdem(); break;
                case 11: IniciarOrdem(); break;
                case 12: ConcluirOrdem(); break;
                case 13: CancelarOrdem(); break;
                case 14: ConsultarOrdem(); break;
                case 15: MostrarHistoricoPorVeiculo(); break;
                case 16: ListarClientes(); break;
                case 17: ListarFuncionarios(); break;
                case 18: ListarPecas(); break;
                case 19: MostrarFolhaSalarial(); break;
                case 20: GerarOrcamento(); break;
                case 21: CarregarDemonstracao(); break;
                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }
            SalvarDados();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Dado inválido: " + ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Operação não permitida: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro inesperado: " + ex.Message);
        }
    }

    private static string LerTexto(string mensagem)
    {
        Console.Write(mensagem);
        string texto = Console.ReadLine();
        if (texto == null)
        {
            return "";
        }
        return texto.Trim();
    }

    private static int LerInteiro(string mensagem)
    {
        while (true)
        {
            string texto = LerTexto(mensagem);
            int valor;
            if (int.TryParse(texto, out valor))
            {
                return valor;
            }
            Console.WriteLine("Digite um número inteiro válido.");
        }
    }

    private static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            string texto = LerTexto(mensagem);
            decimal valor;
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out valor))
            {
                return valor;
            }
            Console.WriteLine("Digite um valor válido, usando vírgula para os centavos (exemplo: 35,50).");
        }
    }

    private static bool LerSimNao(string mensagem)
    {
        while (true)
        {
            string resposta = LerTexto(mensagem).ToLower();
            if (resposta == "s")
            {
                return true;
            }
            if (resposta == "n")
            {
                return false;
            }
            Console.WriteLine("Responda com s ou n.");
        }
    }

    private static void CadastrarCliente()
    {
        string nome = LerTexto("Nome: ");
        string cpf = LerTexto("CPF (11 números): ");
        string telefone = LerTexto("Telefone (DDD + número, só números): ");
        Cliente cliente = oficina.CadastrarCliente(nome, cpf, telefone);
        Console.WriteLine("Cliente cadastrado: " + cliente.Descrever());
    }

    private static void CadastrarVeiculo()
    {
        string cpf = LerTexto("CPF do cliente: ");
        string placa = LerTexto("Placa (ABC1D23 ou ABC1234): ");
        string modelo = LerTexto("Modelo: ");
        int ano = LerInteiro("Ano: ");
        int quilometragem = LerInteiro("Quilometragem atual: ");
        Veiculo veiculo = oficina.CadastrarVeiculo(cpf, placa, modelo, ano, quilometragem);
        Console.WriteLine("Veículo cadastrado: " + veiculo.Descrever());
    }

    private static void CadastrarMecanico()
    {
        string nome = LerTexto("Nome: ");
        string cpf = LerTexto("CPF (11 números): ");
        string telefone = LerTexto("Telefone (DDD + número, só números): ");
        decimal salario = LerDecimal("Salário base: ");
        string especialidade = LerTexto("Especialidade: ");
        decimal comissao = LerDecimal("Percentual de comissão (0 a 100): ");
        Mecanico mecanico = oficina.CadastrarMecanico(nome, cpf, telefone, salario, especialidade, comissao);
        Console.WriteLine("Mecânico cadastrado: " + mecanico.Descrever());
    }

    private static void CadastrarAtendente()
    {
        string nome = LerTexto("Nome: ");
        string cpf = LerTexto("CPF (11 números): ");
        string telefone = LerTexto("Telefone (DDD + número, só números): ");
        decimal salario = LerDecimal("Salário base: ");
        decimal bonus = LerDecimal("Bônus fixo: ");
        Atendente atendente = oficina.CadastrarAtendente(nome, cpf, telefone, salario, bonus);
        Console.WriteLine("Atendente cadastrado: " + atendente.Descrever());
    }

    private static void CadastrarPeca()
    {
        string nome = LerTexto("Nome da peça: ");
        decimal preco = LerDecimal("Preço unitário: ");
        int quantidade = LerInteiro("Quantidade em estoque: ");
        Peca peca = oficina.CadastrarPeca(nome, preco, quantidade);
        Console.WriteLine("Peça cadastrada: " + peca.Descrever());
    }

    private static void ReporEstoque()
    {
        int codigo = LerInteiro("Código da peça: ");
        int quantidade = LerInteiro("Quantidade a adicionar: ");
        oficina.ReporEstoque(codigo, quantidade);
        Console.WriteLine("Estoque atualizado: " + oficina.BuscarPeca(codigo).Descrever());
    }

    private static void AtualizarQuilometragem()
    {
        string placa = LerTexto("Placa do veículo: ");
        int quilometragem = LerInteiro("Nova quilometragem: ");
        oficina.AtualizarQuilometragem(placa, quilometragem);
        Console.WriteLine("Quilometragem atualizada: " + oficina.BuscarVeiculo(placa).Descrever());
    }

    private static void AbrirOrdem()
    {
        string cpfCliente = LerTexto("CPF do cliente: ");
        string placa = LerTexto("Placa do veículo: ");
        string cpfMecanico = LerTexto("CPF do mecânico responsável: ");
        OrdemServico ordem = oficina.AbrirOrdem(cpfCliente, placa, cpfMecanico, DateTime.Now);
        Console.WriteLine("Ordem aberta com o número " + ordem.Numero + ".");
    }

    private static void LancarServicoNaOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        OrdemServico ordem = oficina.BuscarOrdem(numero);
        if (ordem == null)
        {
            Console.WriteLine("Ordem de serviço não encontrada.");
            return;
        }
        Servico servico = CriarServico();
        oficina.LancarServico(numero, servico);
        Console.WriteLine("Serviço lançado: " + servico.Descrever());
    }

    private static void LancarPecaNaOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        int codigo = LerInteiro("Código da peça: ");
        int quantidade = LerInteiro("Quantidade: ");
        oficina.LancarPeca(numero, codigo, quantidade);
        Console.WriteLine("Peça lançada na ordem " + numero + ".");
    }

    private static void IniciarOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        oficina.IniciarOrdem(numero);
        Console.WriteLine("Ordem " + numero + " em andamento.");
    }

    private static void ConcluirOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        oficina.ConcluirOrdem(numero);
        OrdemServico ordem = oficina.BuscarOrdem(numero);
        Console.WriteLine("Ordem " + numero + " concluída. Total a cobrar: " + ordem.CalcularTotal().ToString("C2"));
    }

    private static void CancelarOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        oficina.CancelarOrdem(numero);
        Console.WriteLine("Ordem " + numero + " cancelada. As peças usadas voltaram ao estoque.");
    }

    private static Servico CriarServico()
    {
        Console.WriteLine("1 - Revisão");
        Console.WriteLine("2 - Troca de óleo");
        Console.WriteLine("3 - Alinhamento");
        int tipo = LerInteiro("Tipo de serviço: ");

        Servico servico;
        if (tipo == 1)
        {
            int quilometragem = LerInteiro("Quilometragem do veículo na revisão: ");
            servico = new Revisao("Revisão", ValorBaseRevisao, quilometragem);
        }
        else if (tipo == 2)
        {
            decimal litros = LerDecimal("Litros de óleo: ");
            decimal precoLitro = LerDecimal("Preço do litro: ");
            servico = new TrocaDeOleo("Troca de óleo", ValorBaseTrocaDeOleo, litros, precoLitro);
        }
        else if (tipo == 3)
        {
            bool grande = LerSimNao("O veículo é grande (caminhonete ou caminhão)? (s/n): ");
            servico = new Alinhamento("Alinhamento", ValorBaseAlinhamento, grande);
        }
        else
        {
            throw new ArgumentException("Tipo de serviço inválido.");
        }
        return servico;
    }

    private static void MostrarOrdem(OrdemServico ordem)
    {
        Console.WriteLine("Ordem nº " + ordem.Numero + " | Status: " + ordem.Status + " | Aberta em " + ordem.DataAbertura.ToString("dd/MM/yyyy HH:mm"));
        Console.WriteLine("Cliente: " + ordem.Cliente.Nome);
        Console.WriteLine("Veículo: " + ordem.Veiculo.Modelo + " (" + ordem.Veiculo.Placa + ")");
        Console.WriteLine("Mecânico: " + ordem.Mecanico.Nome);

        Console.WriteLine("Serviços:");
        if (ordem.Servicos.Count == 0)
        {
            Console.WriteLine("  (nenhum)");
        }
        foreach (Servico servico in ordem.Servicos)
        {
            Console.WriteLine("  - " + servico.Descrever());
        }

        Console.WriteLine("Peças:");
        if (ordem.Pecas.Count == 0)
        {
            Console.WriteLine("  (nenhuma)");
        }
        foreach (Peca peca in ordem.Pecas)
        {
            Console.WriteLine("  - " + peca.Quantidade + "x " + peca.Nome + " = " + peca.CalcularSubtotal().ToString("C2"));
        }

        Console.WriteLine("Total: " + ordem.CalcularTotal().ToString("C2"));
    }

    private static void ConsultarOrdem()
    {
        int numero = LerInteiro("Número da ordem: ");
        OrdemServico ordem = oficina.BuscarOrdem(numero);
        if (ordem == null)
        {
            Console.WriteLine("Ordem de serviço não encontrada.");
            return;
        }
        MostrarOrdem(ordem);
    }

    private static void MostrarHistoricoPorVeiculo()
    {
        string placa = LerTexto("Placa do veículo: ");
        Veiculo veiculo = oficina.BuscarVeiculo(placa);
        if (veiculo == null)
        {
            Console.WriteLine("Veículo não encontrado.");
            return;
        }
        List<OrdemServico> historico = oficina.HistoricoPorVeiculo(placa);
        if (historico.Count == 0)
        {
            Console.WriteLine("Nenhuma ordem registrada para " + veiculo.Descrever() + ".");
            return;
        }
        Console.WriteLine("Histórico de " + veiculo.Descrever());
        foreach (OrdemServico ordem in historico)
        {
            Console.WriteLine();
            MostrarOrdem(ordem);
        }
    }

    private static void ListarClientes()
    {
        if (oficina.Clientes.Count == 0)
        {
            Console.WriteLine("Nenhum cliente cadastrado.");
            return;
        }
        foreach (Cliente cliente in oficina.Clientes)
        {
            Console.WriteLine(cliente.Descrever());
            foreach (Veiculo veiculo in cliente.Veiculos)
            {
                Console.WriteLine("    - " + veiculo.Descrever());
            }
        }
    }

    private static void ListarFuncionarios()
    {
        if (oficina.Funcionarios.Count == 0)
        {
            Console.WriteLine("Nenhum funcionário cadastrado.");
            return;
        }
        foreach (Funcionario funcionario in oficina.Funcionarios)
        {
            Console.WriteLine(funcionario.Descrever() + " | Salário: " + funcionario.CalcularSalario().ToString("C2"));
        }
    }

    private static void ListarPecas()
    {
        if (oficina.Pecas.Count == 0)
        {
            Console.WriteLine("Nenhuma peça cadastrada.");
            return;
        }
        foreach (Peca peca in oficina.Pecas)
        {
            Console.WriteLine(peca.Descrever());
        }
    }

    private static void MostrarFolhaSalarial()
    {
        if (oficina.Funcionarios.Count == 0)
        {
            Console.WriteLine("Nenhum funcionário cadastrado.");
            return;
        }
        foreach (Funcionario funcionario in oficina.Funcionarios)
        {
            Console.WriteLine(funcionario.Nome + ": " + funcionario.CalcularSalario().ToString("C2"));
        }
        Console.WriteLine("Total da folha: " + oficina.CalcularFolhaSalarial().ToString("C2"));
    }

    private static void GerarOrcamento()
    {
        string cpf = LerTexto("CPF do cliente: ");
        Cliente cliente = oficina.BuscarCliente(cpf);
        if (cliente == null)
        {
            Console.WriteLine("Cliente não encontrado.");
            return;
        }
        string placa = LerTexto("Placa do veículo: ");
        Veiculo veiculo = cliente.BuscarVeiculo(placa);
        if (veiculo == null)
        {
            Console.WriteLine("Esse veículo não pertence ao cliente informado.");
            return;
        }

        Orcamento orcamento = new Orcamento(veiculo, MargemOrcamento);
        bool adicionando = true;
        while (adicionando)
        {
            orcamento.AdicionarServico(CriarServico());
            adicionando = LerSimNao("Adicionar outro serviço? (s/n): ");
        }
        Console.WriteLine();
        Console.WriteLine(orcamento.Descrever());
    }

    private static void CarregarDemonstracao()
    {
        if (oficina.Clientes.Count > 0 || oficina.Funcionarios.Count > 0)
        {
            Console.WriteLine("Já existem dados cadastrados. A demonstração só pode ser carregada com o sistema vazio.");
            return;
        }
        DadosDemonstracao.Popular(oficina);
        Console.WriteLine("Dados de demonstração carregados: 2 clientes, 3 veículos, 3 funcionários, 3 peças e 3 ordens.");
    }
}
