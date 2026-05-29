using System;

class Repository
{
    public void SaveNew(Product)
    {

    }

    public List<Product> GetAllProducts()
    {
        return new()
            {
                new() {
                    Id=1,
                    Name="Wood",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 1",
                    katergori="Byggematerialer",
                    erUdgået=false,
                    AntalPaaLager=10,
                    Enhedspris=100
                },
                new() {
                    Id=2,
                    Name="Sprite",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 2",
                    katergori="Drikkevarer",
                    erUdgået=false,
                    AntalPaaLager=20,
                    Enhedspris=200
                },
                new() {
                    Id=3,
                    Name="Sunglasses",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 3",
                    katergori="Accessories",
                    erUdgået=false,
                    AntalPaaLager=30,
                    Enhedspris=300
                },
                new() {
                    Id=4,
                    Name="Hammer",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 4",
                    katergori="Byggematerialer",
                    erUdgået=false,
                    AntalPaaLager=40,
                    Enhedspris=400
                },
                new() {
                    Id=5,
                    Name="Coca-Cola",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 5",
                    katergori="Drikkevarer",
                    erUdgået=false,
                    AntalPaaLager=50,
                    Enhedspris=500
                    },
                    new() {
                    Id=6,
                    Name="Watch",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 6",
                    katergori="Accessories",
                    erUdgået=false,
                    AntalPaaLager=60,
                    Enhedspris=600

            },
                    new() 
                    { 
                    Id=7,
                    Name="Gloves",
                    DatoAfOpprettelse=DateTime.Now,
                    Beskrivelse="Description 7",
                    katergori="Accessories",
                    erUdgået=false,
                    AntalPaaLager=70,
                    Enhedspris=700
            },

                    new ()
                    {
                        Id=8,
                        Name= "Bricks",
                        DatoAfOpprettelse=DateTime.Now,
                        Beskrivelse="Description 8",
                        katergori="Byggematerialer",
                        erUdgået=false,
                        AntalPaaLager=80,
                        Enhedspris=800
                        },

                    new()
                    {
                        Id=9,
                        Name="Fanta",
                        DatoAfOpprettelse=DateTime.Now,
                        Beskrivelse="Description 9",
                        katergori="Drikkevarer",
                        erUdgået=false,
                        AntalPaaLager=90,
                        Enhedspris=900
                    },

                    new()
                    {
                        Id=10,
                        Name="Nails",
                        DatoAfOpprettelse=DateTime.Now,
                        Beskrivelse="Description 10",
                        katergori="Byggematerialer",
                        erUdgået=false,
                        AntalPaaLager=100,
                        Enhedspris=1000
                    }




            };
    }

    public void Update(Product product)
    {

    }

    public void Delete(Product product)
    {

    }
}
