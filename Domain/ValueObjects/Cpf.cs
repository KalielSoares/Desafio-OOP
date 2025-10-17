namespace Corretora_Imobiliaria;

public record Cpf
{
    private string _Cpf{get;}

    public Cpf(string cpf_)
    {
        if(cpf_.Length != 11)
            throw new ArgumentException("Cpf has 11 digits, please verify.");
        if (cpf_.Any(char.IsLetter))
            throw new ArgumentException("Cpf has number only.");
        
        _Cpf = cpf_;

    }

    override public string ToString()
    {
        return _Cpf;
    }
}