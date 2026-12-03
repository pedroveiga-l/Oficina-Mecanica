namespace OficinaMecanica;

public static class DadosDemonstracao
{
    public static void Popular(Oficina oficina)
    {
        oficina.CadastrarCliente("Carlos Eduardo Lima", "11122233344", "31988887777");
        oficina.CadastrarCliente("Mariana Souza", "55566677788", "3133334444");

        oficina.CadastrarVeiculo("11122233344", "ABC1D23", "Fiat Uno", 2015, 82000);
        oficina.CadastrarVeiculo("11122233344", "DEF4567", "Honda CG 160", 2020, 15000);
        oficina.CadastrarVeiculo("55566677788", "GHI8J90", "Volkswagen Gol", 2018, 45000);

        oficina.CadastrarMecanico("Roberto Alves", "99988877766", "31966665555", 2500m, "Motor e suspensão", 10m);
        oficina.CadastrarMecanico("Fernanda Costa", "12345678901", "31955554444", 2600m, "Elétrica", 12m);
        oficina.CadastrarAtendente("Paulo Ribeiro", "10987654321", "31944443333", 1800m, 150m);

        oficina.CadastrarPeca("Filtro de óleo", 35m, 20);
        oficina.CadastrarPeca("Pastilha de freio", 120m, 10);
        oficina.CadastrarPeca("Lâmpada de farol", 25m, 30);

        OrdemServico primeira = oficina.AbrirOrdem("11122233344", "ABC1D23", "99988877766", DateTime.Now.AddDays(-5));
        oficina.LancarServico(primeira.Numero, new TrocaDeOleo("Troca de óleo", 60m, 3.5m, 38m));
        oficina.LancarServico(primeira.Numero, new Alinhamento("Alinhamento", 90m, false));
        oficina.LancarPeca(primeira.Numero, 1, 1);
        oficina.IniciarOrdem(primeira.Numero);
        oficina.ConcluirOrdem(primeira.Numero);

        OrdemServico segunda = oficina.AbrirOrdem("55566677788", "GHI8J90", "12345678901", DateTime.Now.AddDays(-2));
        oficina.LancarServico(segunda.Numero, new Revisao("Revisão", 200m, 45000));
        oficina.LancarPeca(segunda.Numero, 2, 2);
        oficina.IniciarOrdem(segunda.Numero);

        oficina.AbrirOrdem("11122233344", "DEF4567", "99988877766", DateTime.Now);
    }
}
