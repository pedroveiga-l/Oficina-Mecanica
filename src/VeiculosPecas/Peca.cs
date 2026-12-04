namespace OficinaMecanica;

public class Peca
{
    private int codigo;
    private string nome;
    private decimal preco;
    private int quantidade;

    public Peca(int codigo, string nome, decimal preco, int quantidade)
    {
        Codigo = codigo;
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
    }

    public int Codigo
    {
        get { return codigo; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("O código da peça deve ser maior que zero.");
            }
            codigo = value;
        }
    }

    public string Nome
    {
        get { return nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O nome da peça não pode ser vazio.");
            }
            nome = value.Trim();
        }
    }

    public decimal Preco
    {
        get { return preco; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("O preço da peça deve ser maior que zero.");
            }
            preco = value;
        }
    }

    public int Quantidade
    {
        get { return quantidade; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("A quantidade em estoque não pode ficar negativa.");
            }
            quantidade = value;
        }
    }

    public void AdicionarAoEstoque(int quantidadeAdicionada)
    {
        if (quantidadeAdicionada <= 0)
        {
            throw new ArgumentException("A quantidade a adicionar deve ser maior que zero.");
        }
        Quantidade = Quantidade + quantidadeAdicionada;
    }

    public void RetirarDoEstoque(int quantidadeRetirada)
    {
        if (quantidadeRetirada <= 0)
        {
            throw new ArgumentException("A quantidade a retirar deve ser maior que zero.");
        }
        if (quantidadeRetirada > Quantidade)
        {
            throw new InvalidOperationException("Estoque insuficiente de " + Nome + ". Disponível: " + Quantidade + ".");
        }
        Quantidade = Quantidade - quantidadeRetirada;
    }

    public decimal CalcularSubtotal()
    {
        return Preco * Quantidade;
    }

    public string Descrever()
    {
        return Codigo + " - " + Nome + " | Preço: " + Preco.ToString("C2") + " | Estoque: " + Quantidade;
    }
}
