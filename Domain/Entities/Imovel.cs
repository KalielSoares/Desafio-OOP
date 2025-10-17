namespace Corretora_Imobiliaria;

public abstract class Imovel
{
    private static int _idCounter = 1;
    protected int Id { get; set; }   

    protected Address Address { get; set; }
    protected bool Rented { get; set; } = false;
    protected decimal Value { get; set; } = 0;
    public Owner Owner { get; set; }

    public Imovel()
    {
        Id = _idCounter++;
    }

    public Imovel(string street, int number, Owner owner, decimal value)
    {
        Id = _idCounter++;
        Address = new Address(street, number);
        Value = value;
        Owner = owner;
    }

    public int GetId() => Id; 

    public Address getAddress() => Address;

    public virtual string isRented()
    {
        return $"O Imovel está {(Rented ? "alugado" : "disponível")}";
    }

    public void setRented() => Rented = true;

    public void setAvaliable() => Rented = false;

    public virtual decimal CalculateRent(int days)
    {
        return Value * days;
    }
}