namespace Corretora_Imobiliaria;

public class Apartment : Imovel
{
    int apartmentNumber;
    
    public Apartment(string street,int number, Owner owner, decimal  value, int Apartmentnumber) : base(street, number, owner, value)
    {
        apartmentNumber = Apartmentnumber;
    }
    
    public override string isRented()
    {
        if (Rented == true)
        {
            return $"O apartamento de número {apartmentNumber} está alugado";
        }
        return $"O apartamento de número {apartmentNumber} está disponível";
    }
    
    public override decimal CalculateRent(int days)
    {
        decimal total = base.CalculateRent(days);
        return total + (total * 0.05m);
    }

}