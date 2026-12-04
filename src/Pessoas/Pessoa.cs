namespace OficinaMecanica;

public abstract class Pessoa
{
    private string nome;
    private string cpf;
    private string telefone;

    protected Pessoa(string nome, string cpf, string telefone)
    {
        Nome = nome;
        Cpf = cpf;
        Telefone = telefone;
    }

    public string Nome
    {
        get { return nome; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O nome não pode ser vazio.");
            }
            nome = value.Trim();
        }
    }

    public string Cpf
    {
        get { return cpf; }
        set
        {
            if (value == null || value.Trim().Length != 11 || !TemSomenteNumeros(value.Trim()))
            {
                throw new ArgumentException("O CPF deve ter exatamente 11 números.");
            }
            cpf = value.Trim();
        }
    }

    public string Telefone
    {
        get { return telefone; }
        set
        {
            if (value == null || !TemSomenteNumeros(value.Trim()) || value.Trim().Length < 10 || value.Trim().Length > 11)
            {
                throw new ArgumentException("O telefone deve ter 10 ou 11 números (DDD + número).");
            }
            telefone = value.Trim();
        }
    }

    public abstract string Descrever();

    private static bool TemSomenteNumeros(string texto)
    {
        foreach (char letra in texto)
        {
            if (letra < '0' || letra > '9')
            {
                return false;
            }
        }
        return true;
    }
}
