namespace OficinaMecanica;

public class Alinhamento : Servico
{
    private const decimal AdicionalVeiculoGrande = 40m;

    private bool veiculoGrande;

    public Alinhamento(string descricao, decimal valorBase, bool veiculoGrande)
        : base(descricao, valorBase)
    {
        this.veiculoGrande = veiculoGrande;
    }

    public bool VeiculoGrande
    {
        get { return veiculoGrande; }
    }

    public override decimal CalcularValor()
    {
        if (veiculoGrande)
        {
            return ValorBase + AdicionalVeiculoGrande;
        }
        return ValorBase;
    }
}
