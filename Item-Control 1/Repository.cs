using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Documents;

namespace WpfItemsControls
{
    class Repository
    {
        public void SaveNew(Product product)
        {

        }

        public List<Product> GetAllProducts()
        {
            Product.LastedId = 0;
            var products = new List<Product>
            {

                new Product {
                    Id = Product.LastedId++,
                    Name = "Wood",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 1",
                    katergori = "Byggematerialer",
                    erUdgået = "No",
                    AntalPaaLager = 10,
                    Enhedspris = 100
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Sprite",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 2",
                    katergori = "Drikkevarer",
                    erUdgået = "No",
                    AntalPaaLager = 20,
                    Enhedspris = 200
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Sunglasses",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 3",
                    katergori = "Accessories",
                    erUdgået = "No",
                    AntalPaaLager = 30,
                    Enhedspris = 300
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Hammer",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 4",
                    katergori = "Byggematerialer",
                    erUdgået = "No",
                    AntalPaaLager = 40,
                    Enhedspris = 400
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Coca-Cola",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 5",
                    katergori = "Drikkevarer",
                    erUdgået = "No",
                    AntalPaaLager = 50,
                    Enhedspris = 500
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Watch",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 6",
                    katergori = "Accessories",
                    erUdgået = "No",
                    AntalPaaLager = 60,
                    Enhedspris = 600
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Gloves",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 7",
                    katergori = "Accessories",
                    erUdgået = "No",
                    AntalPaaLager = 70,
                    Enhedspris = 700
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Bricks",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 8",
                    katergori = "Byggematerialer",
                    erUdgået = "No",
                    AntalPaaLager = 80,
                    Enhedspris = 800
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Fanta",
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 9",
                    katergori = "Drikkevarer",
                    erUdgået = "No",
                    AntalPaaLager = 90,
                    Enhedspris = 900
                },
                new Product {
                    Id = Product.LastedId++,
                    Name = "Nails", 
                    DatoAfOpprettelse = DateTime.Now,
                    Beskrivelse = "Description 10",
                    katergori = "Byggematerialer",
                    erUdgået = "No",
                    AntalPaaLager = 100,
                    Enhedspris = 1000
                }

                

            };

            return products.OrderBy(p => p.Name).ToList();
        }

        public void Update(Product product)
        { 
            var getallproducts = GetAllProducts();

            getallproducts.ToList().Add(product);

        }

        public void Delete(Product product)
        {
            
        }
    }
}