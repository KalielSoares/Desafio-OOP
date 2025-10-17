namespace Corretora_Imobiliaria;

public class Owner
{
    
    protected string Name { get; }
    protected Phone PhoneNumber { get; private set; }
    protected Cpf CPF { get; private set;}
    
    protected List<Imovel> Imoveis = new();

    public Owner()
    {
    }
    
    public Owner(string name, string phoneNumber, string cpf)
    {
        Name = name;
        PhoneNumber = new Phone(phoneNumber);
        CPF = new Cpf(cpf);
    }

    public void AddImovel(Imovel imovel)
    {
        Imoveis.Add(imovel);
    }

    public void Remove(Imovel imovel)
    {
        Imoveis.Remove(imovel);
    }
    
    public string OwnerContact()
    {
        return $"Nome: {Name} | Telefone: {PhoneNumber} | CPF: {CPF}";
    }

    public override string ToString()
    {
        return Name + ", "+ PhoneNumber;
    }
}