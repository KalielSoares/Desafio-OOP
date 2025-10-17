using System;
using System.Collections.Generic;
using Corretora_Imobiliaria;

namespace Corretora_Imobiliaria.Domain.Entities
{
    internal class Menu
    {
        private static List<Owner> proprietarios = new();
        private static List<Imovel> imoveis = new();

        public static void Exibir()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========= MENU CORRETORA IMOBILIÁRIA =========");
                Console.WriteLine("1. Cadastrar imóvel (Casa/Apartamento)");
                Console.WriteLine("2. Listar imóveis cadastrados");
                Console.WriteLine("3. Alugar imóvel");
                Console.WriteLine("4. Disponibilizar imóvel");
                Console.WriteLine("5. Calcular valor do aluguel por período");
                Console.WriteLine("6. Excluir imóvel");
                Console.WriteLine("7. Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarImovel();
                        break;
                    case "2":
                        ListarImoveis();
                        break;
                    case "3":
                        AlugarImovel();
                        break;
                    case "4":
                        DisponibilizarImovel();
                        break;
                    case "5":
                        CalcularValorAluguel();
                        break;
                    case "6":
                        ExcluirImovel();
                        break;
                    case "7":
                        Console.WriteLine("Encerrando o sistema...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Pressione qualquer tecla para tentar novamente.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void CadastrarImovel()
        {
            Console.Clear();
            Console.WriteLine("========= CADASTRO DE IMÓVEL =========");

            if (proprietarios.Count == 0)
            {
                Console.WriteLine("Nenhum proprietário cadastrado. Cadastre um agora.");
                CadastrarProprietario();
            }

            Console.WriteLine("Selecione o tipo de imóvel:");
            Console.WriteLine("1. Casa");
            Console.WriteLine("2. Apartamento");
            string tipo = Console.ReadLine();

            Console.Write("Rua: ");
            string rua = Console.ReadLine();

            Console.Write("Número: ");
            int numero = int.Parse(Console.ReadLine());

            Console.Write("Valor do imóvel em dias: ");
            decimal valor = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Selecione o proprietário:");
            for (int i = 0; i < proprietarios.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {proprietarios[i].OwnerContact()}");
            }
            int indice = int.Parse(Console.ReadLine()) - 1;
            Owner ownerSelecionado = proprietarios[indice];

            Imovel imovel;

            if (tipo == "1")
            {
                imovel = new House(rua, numero, ownerSelecionado, valor);
            }
            else
            {
                Console.Write("Número do apartamento: ");
                int numeroApto = int.Parse(Console.ReadLine());
                imovel = new Apartment(rua, numero, ownerSelecionado, valor, numeroApto);
            }

            imoveis.Add(imovel);
            ownerSelecionado.AddImovel(imovel);

            Console.WriteLine("Imóvel cadastrado com sucesso!");
            Console.ReadKey();
        }

        private static void CadastrarProprietario()
        {
            Console.WriteLine("========= CADASTRO DE PROPRIETÁRIO =========");

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Telefone: ");
            string telefone = Console.ReadLine();

            Console.Write("CPF: ");
            string cpf = Console.ReadLine();

            Owner owner = new Owner(nome, telefone, cpf);
            proprietarios.Add(owner);

            Console.WriteLine("✅ Proprietário cadastrado com sucesso!");
            Console.ReadKey();
        }

        private static void ListarImoveis()
        {
            Console.Clear();
            Console.WriteLine("========= LISTA DE IMÓVEIS =========");

            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
            }
            else
            {
                for (int i = 0; i < imoveis.Count; i++)
                {
                    var imovel = imoveis[i];
                    Console.WriteLine($"{i + 1}. {imovel.getAddress()} | Proprietário: {imovel.Owner} | Valor: R${imovel.CalculateRent(1)} | {imovel.isRented()}");
                }
            }

            Console.ReadKey();
        }

        private static void AlugarImovel()
        {
            Console.Clear();
            Console.WriteLine("========= ALUGAR IMÓVEL =========");

            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                Console.ReadKey();
                return;
            }

            ListarImoveis();
            Console.Write("Selecione o número do imóvel para alugar: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            imoveis[indice].setRented();
            Console.WriteLine("Imóvel alugado com sucesso!");
            Console.ReadKey();
        }

        private static void DisponibilizarImovel()
        {
            Console.Clear();
            Console.WriteLine("========= DISPONIBILIZAR IMÓVEL =========");

            ListarImoveis();
            Console.Write("Selecione o número do imóvel para disponibilizar: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            imoveis[indice].setAvaliable();
            Console.WriteLine("Imóvel agora está disponível!");
            Console.ReadKey();
        }

        private static void CalcularValorAluguel()
        {
            Console.Clear();
            Console.WriteLine("========= CALCULAR VALOR DO ALUGUEL =========");

            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                Console.ReadKey();
                return;
            }

            ListarImoveis();
            Console.Write("Selecione o número do imóvel: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Informe o número de dias: ");
            int dias = int.Parse(Console.ReadLine());

            decimal total = imoveis[indice].CalculateRent(dias);
            Console.WriteLine($"Valor total do aluguel por {dias} dias: R${total}");
            Console.ReadKey();
        }

        private static void ExcluirImovel()
        {
            Console.Clear();
            Console.WriteLine("========= EXCLUIR IMÓVEL =========");

            if (imoveis.Count == 0)
            {
                Console.WriteLine("Nenhum imóvel cadastrado.");
                Console.ReadKey();
                return;
            }

            ListarImoveis();
            Console.Write("Selecione o número do imóvel para excluir: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            var imovel = imoveis[indice];
            imovel.Owner.Remove(imovel);
            imoveis.RemoveAt(indice);

            Console.WriteLine("️Imóvel removido com sucesso!");
            Console.ReadKey();
        }
    }
}
