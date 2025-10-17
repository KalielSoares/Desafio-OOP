namespace Corretora_Imobiliaria;

public record Phone
{
    public string Number { get; }

    public Phone(string number)
    {
        if (string.IsNullOrEmpty(number))
            throw new ArgumentException("Invalid number - empty or null");
        if (number.Any(char.IsLetter))
            throw new ArgumentException("Numbers don´t contains letters");
        if (number.Length != 11)
            throw new ArgumentException("Invalid length.");
        
        Number = number;
    }

    public override string ToString()
    {
        return Number;
    }
}