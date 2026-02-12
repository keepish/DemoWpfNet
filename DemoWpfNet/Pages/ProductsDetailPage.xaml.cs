using DemoWpfNet.Models;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Data;

namespace DemoWpfNet.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsDetailPage.xaml
    /// </summary>
    public partial class ProductsDetailPage : Page
    {
        CollectionViewSource products;

        public ProductsDetailPage(Product product)
        {
            InitializeComponent();

            products = (CollectionViewSource)FindResource("productViewSource");

            products.Source = Core.Context.Products.Where(x => x.ProductId == product.ProductId).ToList();        }

        private void Page_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            var manufacturer = (CollectionViewSource)FindResource("manufacturerViewSource");
            var category = (CollectionViewSource)FindResource("categoryViewSource");
            var supplier = (CollectionViewSource)FindResource("supplierViewSource");

            category.Source = Core.Context.Categories.ToList();
            supplier.Source = Core.Context.Suppliers.ToList();
            manufacturer.Source = Core.Context.Manufacturers.ToList();
        }

        private void Button_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            Core.Context.Products.AddOrUpdate(products.View.CurrentItem as Product);
            Core.Context.SaveChanges();
            App.Frame.GoBack();
        }
    }
}
