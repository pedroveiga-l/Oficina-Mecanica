# Sistema de Gerenciamento de Oficina Mecânica

Trabalho Final da disciplina de **Programação Orientada por Objetos**, do curso de Análise e Desenvolvimento de Sistemas (noturno) da PUC Minas, Campus Betim, 2º semestre de 2026. Professor: Jardell Fillipe da Silva.

## Integrantes e o que cada um fez

- **João Paulo Diniz Junior:** hierarquia de serviços (`Servico`, `Revisao`, `TrocaDeOleo`, `Alinhamento`).
- **Luan Carlos Silva Carvalho:** `Veiculo`, `Peca` (com controle de estoque), `IPagavel` e `Orcamento`; arquivo do projeto e `.gitignore`.
- **Pedro Paulo Veiga Lima:** `OrdemServico`, `Oficina` (classe de controle), persistência em JSON, dados de demonstração e `Program.cs` (menu).
- **Renan Guerra Gonçalves:** hierarquia de pessoas (`Pessoa`, `Cliente`, `Funcionario`, `Mecanico`, `Atendente`).

## Descrição do sistema

Aplicação de console em C# que controla o dia a dia de uma oficina mecânica de pequeno porte. Ela serve ao atendente e ao gerente, que hoje fazem esse controle de forma manual.

Principais funcionalidades:

- cadastro de clientes, veículos, mecânicos, atendentes e peças;
- controle de estoque, com reposição e atualização de quilometragem;
- abertura de ordens de serviço, com lançamento de serviços e peças;
- ciclo da ordem: aberta, em andamento, concluída ou cancelada;
- cálculo do valor total da ordem e geração de orçamento;
- histórico de ordens por veículo;
- folha salarial, com comissão dos mecânicos;
- salvamento automático dos dados em arquivo JSON.

Regras de negócio principais: cada ordem pertence a um cliente, um veículo e um mecânico; uma ordem fechada não aceita novos serviços nem peças; o estoque nunca fica negativo; a quilometragem de um veículo nunca diminui.

## Os quatro pilares no código

- **Abstração:** `Pessoa`, `Funcionario` e `Servico` são classes abstratas; `IPagavel` é uma interface implementada por `OrdemServico` e `Orcamento`.
- **Encapsulamento:** atributos privados com propriedades que validam os dados (CPF, telefone, placa, ano, quilometragem, salário, preço, estoque e status da ordem).
- **Herança:** `Pessoa` → `Cliente` e `Funcionario` → `Mecanico` e `Atendente`; `Servico` → `Revisao`, `TrocaDeOleo` e `Alinhamento`.
- **Polimorfismo:** `CalcularValor()` em cada serviço, `CalcularSalario()` em cada funcionário e `CalcularTotal()` em cada item `IPagavel`.

## Estrutura do projeto

```
OficinaMecanica/
  Program.cs            menu e leitura de dados
  Pessoas/              Pessoa, Cliente, Funcionario, Mecanico, Atendente
  Servicos/             Servico, Revisao, TrocaDeOleo, Alinhamento
  VeiculosPecas/        Veiculo, Peca, IPagavel, Orcamento
  Sistema/              OrdemServico, StatusOrdem, Oficina,
                        ArmazenamentoJson, DadosArquivo, DadosDemonstracao
```

## Como compilar e executar

Requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download).

Pelo terminal:

```
git clone https://github.com/pedroveiga-l/Oficina-Mecanica.git
cd Oficina-Mecanica/OficinaMecanica
dotnet run
```

Pelo Visual Studio: abra o arquivo `OficinaMecanica/OficinaMecanica.csproj` e execute com F5.

Para ver o sistema com dados, use a **opção 21** do menu (dados de demonstração). Os dados ficam salvos em `dados_oficina.json`, na pasta do executável; apague esse arquivo para começar do zero.

## Itens opcionais implementados

- Persistência de dados em arquivo JSON, com `System.Text.Json` (nenhuma biblioteca externa foi usada).

## Tecnologias

- C# com .NET 8
- Aplicação de console
