namespace Corretora_Imobiliaria;

public record Name
{
    private string _Name { get; }

    public Name(string name)
    {
        if (name.Length <= 2)
            throw new ArgumentException("The length of name must contain more than 2 letters.");
        if (name.Contains("0-9"))
            throw new ArgumentException("Names don´t have numbers");
        
        _Name = name;
    }
};