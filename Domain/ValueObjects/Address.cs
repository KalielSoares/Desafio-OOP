using System.Globalization;

namespace Corretora_Imobiliaria;

public record Address
{
    private string _Street { get; }
    private int _Number { get; }

    public Address(string street, int number)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Invalid street");

        if (number <= 0)
            throw new ArgumentException("Number must be greater than zero");
       
        _Street = street;
        _Number = number;
        
    }

    public override string ToString()
    {
        return _Street + ", " + _Number ;
    }
};