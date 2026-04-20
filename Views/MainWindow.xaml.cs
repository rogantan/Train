using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Train.Controllers;
using Train.Models;
using System.IO;
using System.Reflection;

namespace Train.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Database db = Database.getInstance();
        string projectPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        string sortParam = "";
        public MainWindow(User user = null)
        {
            InitializeComponent();
            PrintList(db.Products.ToList());
            if (user != null)
            {
                NameBox.Text = user.Fio;
                string role = user.Role.Name;
                switch (role)
                {
                    case "Администратор":
                        AdminOnly.Visibility = Visibility.Visible;
                        NotClient.Visibility = Visibility.Visible;
                        Products.MouseDoubleClick += Products_MouseDoubleClick;
                        break;
                    case "Менеджер":
                        NotClient.Visibility = Visibility.Visible;
                        break;
                    case "Клиент":
                        break;
                }
            }
            else
            {
                NameBox.Text = "Гость";
            }
                var suppliers = new List<Supplier> { new Supplier() { Id = -1, Name = "Все поставщики" } };
            suppliers.AddRange(db.Suppliers.ToList());
            Suppliers.ItemsSource = suppliers;


        }


        void PrintList(List<Product> products)
        {
            Products.ItemsSource = products.Select(x => new ItemController(x)).ToList();
        }

        private void Poisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            Sort();
        }

        private void Up_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Content.ToString() == "По возрастанию")
            {
                sortParam = "По возрастанию";
            }
            else if (radio.Content.ToString() == "По убыванию")
            {
                sortParam = "По убыванию";
            }
            Sort();
        }

        private void Suppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Sort();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            if (addProductWindow.ShowDialog() == true)
            {
                db.Products.Add(addProductWindow.Product);
                db.SaveChanges();
                MessageBox.Show("Товар успешно добавлен");
                PrintList(db.Products.ToList());
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = Products.SelectedItem as ItemController;
            if (selectedProduct != null)
            {
                var product = selectedProduct.DataContext as Product;
                if (product != null)
                {
                    var orders = db.OrderProducts.Where(x => x.ProductId == product.Id).Any();
                    if (orders)
                    {
                        MessageBox.Show("Этот товар содержится в заказах", "Ошибка");
                    }
                    else
                    {
                        db.Products.Remove(product);
                        db.SaveChanges();
                        MessageBox.Show("Товар успешно удален", "Уведомление");
                        PrintList(db.Products.ToList());
                        if (!string.IsNullOrWhiteSpace(product.Photo))
                        {
                            if (File.Exists(System.IO.Path.Combine(projectPath, "Images", "Save", product.Photo)))
                            {
                                File.Delete(System.IO.Path.Combine(projectPath, "Images", "Save", product.Photo));
                            }
                            
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Товар не выбран");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Authorization authorization = new Authorization();
            authorization.Show();
            this.Close();
        }

        void Sort()
        {
            List<Product> prods = db.Products.ToList();
            prods = prods.Where(x => x.Articul.Contains(Poisk.Text) || x.Name.Name1.Contains(Poisk.Text) ||
            x.Category.Name.Contains(Poisk.Text) || x.Supplier.Name.Contains(Poisk.Text) || x.Creator.Name.Contains(Poisk.Text))
                .Where(x => x.Supplier.Id == ((Supplier)Suppliers.SelectedItem).Id || ((Supplier)Suppliers.SelectedItem).Name == "Все поставщики").ToList();

            if (sortParam == "По возрастанию")
            {
                prods = prods.OrderBy(x => x.Count).ToList();
            }
            else if (sortParam == "По убыванию")
            {
                 prods = prods.OrderByDescending(x => x.Count).ToList();
            }
            PrintList(prods);
        }

        private void Products_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedProduct = Products.SelectedItem as ItemController;
            if (selectedProduct != null)
            {
                var product = selectedProduct.DataContext as Product;
                if (product != null)
                {
                    AddProductWindow addProductWindow = new AddProductWindow() { Product=product };
                    if (addProductWindow.ShowDialog() == true)
                    {
                        db.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                        db.SaveChanges();
                        MessageBox.Show("Товар успешно изменен", "Уведомление");
                        PrintList(db.Products.ToList());
                    }
                }
            }
            else
            {
                MessageBox.Show("Товар не выбран");
            }
        }
    }
}
