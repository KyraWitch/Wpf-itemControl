using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace WpfItemsControls
{
    public class Product
    {
        public static int LastedId = 0;
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required DateTime? DatoAfOpprettelse { get; set; }
        public required string Beskrivelse { get; set; }
        public required string katergori { get; set; }
        public required string erUdgået { get; set; }
        public required int AntalPaaLager { get; set; }
        public required int Enhedspris { get; set; }
        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Created On: {DatoAfOpprettelse}, Description: {Beskrivelse}, Category: {katergori}, Discontinued: {erUdgået}, Stock Quantity: {AntalPaaLager}, Unit Price: {Enhedspris}";
        }

    }

    public class Accessories
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required DateTime? DatoAfOpprettelse { get; set; }
        public required string Beskrivelse { get; set; }
        public required string katergori { get; set; }
        public required bool erUdgået { get; set; }
        public required int AntalPaaLager { get; set; }
        public required int Enhedspris { get; set; }
        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Created On: {DatoAfOpprettelse}, Description: {Beskrivelse}, Category: {katergori}, Discontinued: {erUdgået}, Stock Quantity: {AntalPaaLager}, Unit Price: {Enhedspris}";
        }

    }
    public class Byggematerialer
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required DateTime? DatoAfOpprettelse { get; set; }
        public required string Beskrivelse { get; set; }
        public required string katergori { get; set; }
        public required bool erUdgået { get; set; }
        public required int AntalPaaLager { get; set; }
        public required int Enhedspris { get; set; }

        public override string ToString()
        {
            var erUdgået = this.erUdgået ? "Yes" : "No";

            return $"ID: {Id}, Name: {Name}, Created On: {DatoAfOpprettelse}, Description: {Beskrivelse}, Category: {katergori}, Discontinued: {erUdgået}, Stock Quantity: {AntalPaaLager}, Unit Price: {Enhedspris}";
        }
    }

    

}

