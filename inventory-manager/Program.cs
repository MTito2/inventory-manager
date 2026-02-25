using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace InventoryManager
{
    public class Product
    {
        public int id { get; set; }
        public string name { get; set; }
        public float price { get; set; }
        public int quantity { get; set; }
    }

    class Program
    {
        static List<Product> products = new List<Product>();

        enum Options { Add = 1, Delete = 2, Update = 3, View = 4, Exit = 5 }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Selecione uma das opções abaixo: ");
                Console.WriteLine();
                Console.WriteLine("[1] Adicionar\n[2] Deletar\n[3] Atualizar\n[4] Listar\n[5] Sair");

                int index = int.Parse(Console.ReadLine());
                Options selectedOption = (Options)index;
                Console.Clear();

                switch (selectedOption)
                {
                    case Options.Add:
                        Console.WriteLine("Preencha as informações do produto abaixo");

                        Console.Write("Nome: ");
                        string productName = Console.ReadLine();

                        Console.Write("Preço: ");
                        float productPrice = float.Parse(Console.ReadLine());

                        Console.Write("Quantidade: ");
                        int productQtd = int.Parse(Console.ReadLine());
                        Console.Clear();

                        Product product = new Product();

                        product.name = productName;
                        product.price = productPrice;
                        product.quantity = productQtd;

                        AddProduct(product);

                        Console.WriteLine($"Produto: '{productName}' adicionado com sucesso.");
                        Console.WriteLine("=============================================");

                        break;

                    case Options.Delete:
                        Console.Write("Informe o ID do produto que será deletado: ");
                        int idToDelete = int.Parse(Console.ReadLine());
                        DeleteProduct(idToDelete);

                        Console.WriteLine("Produto deletado com sucesso.");
                        Console.WriteLine("=============================================");

                        break;

                    case Options.Update:
                        Console.Write("Digite o ID do produto que será alterado: ");
                        int idToModify = int.Parse(Console.ReadLine());

                        Console.Write("Novo nome: ");
                        string newName = Console.ReadLine();

                        Console.Write("Novo preço: ");
                        float newPrice = float.Parse(Console.ReadLine());

                        Console.Write("Nova Quantidade: ");
                        int newQtd = int.Parse(Console.ReadLine());

                        UpdateProduct(idToModify, newName, newPrice, newQtd);

                        Console.WriteLine("Produto alterado com sucesso.");
                        Console.WriteLine("=============================================");

                        break;

                    case Options.View:

                        ViewProducts();
                        Console.WriteLine("=============================================");
                        break;

                    case Options.Exit:
                        break;

                    default:
                        Console.WriteLine("Opção Inválida");
                        break;
                }
            }

        }

        static void AddProduct(Product product)
        {
            int productsNumber = products.Count + 1;
            product.id = productsNumber;
            products.Add(product);
        }

        static void DeleteProduct(int productId)
        {
            int indiceToRemove = -1;
            bool searchSucess = false;

            foreach (Product product in products)
            {
                indiceToRemove ++;

                if (product.id == productId)
                {
                    searchSucess = true;
                    break;
                }
            }

            if (searchSucess)
            {
                products.RemoveAt(indiceToRemove);
            }
        }

        static void UpdateProduct(int productId, string productName, float productPrice, int productQtd)
        {
            foreach (Product product in products)
            {
                if (product.id == productId)
                {   
                    if (product.name != productName)
                    {
                        product.name = productName;
                    }

                    if (product.price != productPrice)
                    {
                        product.price = productPrice; 
                    }

                    if (product.quantity != productQtd)
                    {
                        product.quantity = productQtd;
                    }

                    break;
                }
            }
        }

        static void ViewProducts()
        {
            foreach (Product product in products)
            {
                Console.WriteLine($"ID: {product.id}| Nome: {product.name} | Preço: R$ {product.price} | Quantidade: {product.quantity}");
            }
        }
    }
}
