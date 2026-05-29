
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace WpfItemsControls
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
     public partial class MainWindow : Window
    {
        

        public ObservableCollection<Product> Products { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new ViewModel();

            

            



        }


        

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Product? selectedProduct = listBox.SelectedItem as Product;
            textBlock_Products.Text = selectedProduct.Name;
            // ... osv.
        }


        // Radiobuttons
        public void Drinks_Checked(object sender, RoutedEventArgs e)
        {
            rb_drinks.IsEnabled = true;
        }

        public void BulidingMaterial_Checked(object sender, RoutedEventArgs e)
        {
            rb_building_material.IsEnabled = true;
        }

        public void Accessories_Checked(object sender, RoutedEventArgs e)
        {
           rb_accessories.IsEnabled = true;
        }

        public void ErUdgået_Checked(object sender, RoutedEventArgs e)
        {
            rb_ErUdgået.IsEnabled = true;
        }

        //Unchecked

        public void Drinks_Unchecked(object sender, RoutedEventArgs e)
        {
            rb_drinks.IsEnabled = false;
        }

        public void BulidingMaterial_Unchecked(object sender, RoutedEventArgs e)
        {
            rb_building_material.IsEnabled = false;
        }

        public void Accessories_Unchecked(object sender, RoutedEventArgs e)
        {
            rb_accessories.IsEnabled = false;
        }

        public void ErUdgået_Unchecked(object sender, RoutedEventArgs e)
        {
            rb_ErUdgået.IsEnabled = false;
        }

        //Tilføj-Button
        private void Tilføj_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_name.Text) ||
                string.IsNullOrWhiteSpace(tb_description.Text) ||
                string.IsNullOrWhiteSpace(tb_price.Text) ||
                string.IsNullOrWhiteSpace(tb_amount.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!int.TryParse(tb_price.Text, out int price) || !int.TryParse(tb_amount.Text, out int amount))
            {
                MessageBox.Show("Please enter valid numbers for price and amount.");
                return;
            }



            var E_U = (rb_ErUdgået.IsChecked ?? false) ? "Yes" : "No";

            
            

            var Cate = rb_drinks.IsChecked == true ? "Drinks" :
                       rb_building_material.IsChecked == true ? "Building Material" :
                       rb_accessories.IsChecked == true ? "Accessories" : "Uncategorized";
                       
                       

            var name = tb_name.Text;
            var description = tb_description.Text;



            Product product = new Product
            {
               Id = Product.LastedId++,
               Name = name,
                DatoAfOpprettelse = DateTime.Now,
                Beskrivelse = description,
                katergori = Cate,
                erUdgået = E_U,
                AntalPaaLager = amount,
                Enhedspris = price

            };
            temp.Text = product.ToString();


        }

        

        
    }
}
