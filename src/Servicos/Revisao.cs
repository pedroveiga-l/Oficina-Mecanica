namespace OficinaMecanica;

public class Revisao : Servico
{
    private const int LimiteFaixaUm = 20000;
    private const int LimiteFaixaDois = 60000;
    private const decimal AdicionalFaixaDois = 80m;
    private const decimal AdicionalFaixaTres = 150m;

    private int quilometragem;

    public Revisao(string descricao, decimal valorBase, int quilometragem)
        : base(descricao, valorBase)
    {
        Quilometragem = quilometragem;
    }

    public int Quilometragem
    {
        get { return quilometragem; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("A quilometragem da revisão não pode ser negativa.");
            }
            quilometragem = value;
        }
    }

    public override decimal CalcularValor()
    {
        if (quilometragem <= LimiteFaixaUm)
        {
            return ValorBase;
        }
        if (quilometragem <= LimiteFaixaDois)
        {
            return ValorBase + AdicionalFaixaDois;
        }
        return ValorBase + AdicionalFaixaTres;
    }
}
