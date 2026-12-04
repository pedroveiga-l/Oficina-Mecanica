namespace OficinaMecanica;

public class Veiculo
{
    private string placa;
    private string modelo;
    private int ano;
    private int quilometragem;

    public Veiculo(string placa, string modelo, int ano, int quilometragem)
    {
        Placa = placa;
        Modelo = modelo;
        Ano = ano;
        Quilometragem = quilometragem;
    }

    public string Placa
    {
        get { return placa; }
        set
        {
            string normalizada = NormalizarPlaca(value);
            if (!PlacaValida(normalizada))
            {
                throw new ArgumentException("Placa inválida. Use o formato ABC1D23 ou ABC1234.");
            }
            placa = normalizada;
        }
    }

    public string Modelo
    {
        get { return modelo; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O modelo do veículo não pode ser vazio.");
            }
            modelo = value.Trim();
        }
    }

    public int Ano
    {
        get { return ano; }
        set
        {
            if (value < 1900 || value > DateTime.Now.Year)
            {
                throw new ArgumentException("O ano do veículo deve estar entre 1900 e " + DateTime.Now.Year + ".");
            }
            ano = value;
        }
    }

    public int Quilometragem
    {
        get { return quilometragem; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("A quilometragem não pode ser negativa.");
            }
            if (value < quilometragem)
            {
                throw new ArgumentException("A quilometragem não pode diminuir (atual: " + quilometragem + " km).");
            }
            quilometragem = value;
        }
    }

    public bool TemPlaca(string outraPlaca)
    {
        return placa == NormalizarPlaca(outraPlaca);
    }

    public string Descrever()
    {
        return placa + " | " + modelo + " | Ano: " + ano + " | " + quilometragem + " km";
    }

    private static string NormalizarPlaca(string texto)
    {
        if (texto == null)
        {
            return "";
        }
        return texto.Trim().ToUpper().Replace("-", "");
    }

    private static bool PlacaValida(string texto)
    {
        if (texto.Length != 7)
        {
            return false;
        }
        for (int i = 0; i < 3; i++)
        {
            if (!char.IsLetter(texto[i]))
            {
                return false;
            }
        }
        if (!char.IsDigit(texto[3]))
        {
            return false;
        }
        if (!char.IsLetterOrDigit(texto[4]))
        {
            return false;
        }
        if (!char.IsDigit(texto[5]) || !char.IsDigit(texto[6]))
        {
            return false;
        }
        return true;
    }
}
