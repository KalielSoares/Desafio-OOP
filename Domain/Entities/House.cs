namespace Corretora_Imobiliaria;

public class House : Imovel
{
    public House()
    {
        
    }

    public House(string street,int number, Owner owner, decimal  value) : base(street, number, owner, value)
    {
        
    }

    public override string isRented()
    {
        if (Rented == true)
        {
            return "A casa está alugada";
        }
        return "A casa está disponível";
    }
}