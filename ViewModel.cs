using System;

public class Class1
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
            foreach (Product p in products)q
            {
                Products.Add(p);
            }
        }
    }

}
