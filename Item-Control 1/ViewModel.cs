using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;





namespace WpfItemsControls
{

    class ViewModel
    {
        public ViewModel()
        {
            Products = new ObservableCollection<Product>();
            LoadProducts();
        }

        public ObservableCollection<Product> Products { get; set; }

        public void LoadProducts()
        {
            Repository repository = new Repository();
            List<Product> products = repository.GetAllProducts();
            Products.Clear();
            foreach (Product p in products) 
                    {
                Products.Add(p);
            }
        }
    }



}