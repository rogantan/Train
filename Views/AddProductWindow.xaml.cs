using Microsoft.Win32;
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
using Train.Models;
using System.IO;
using System.Reflection;

namespace Train.Views
{
    /// <summary>
    /// Interaction logic for AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        Database db = Database.getInstance();
        public Product Product { get; set; } = new Product();
        BitmapImage selectedImg;
        string imagePath;
        string projectPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        public AddProductWindow()
        {
            InitializeComponent();
            Names.ItemsSource = db.Names.ToList();
            Units.ItemsSource = db.Units.ToList();
            Categories.ItemsSource = db.Categories.ToList();
            Suppliers.ItemsSource = db.Suppliers.ToList();
            Creators.ItemsSource = db.Creators.ToList();
            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Units.SelectedItem != null && Names.SelectedItem != null && Categories.SelectedItem != null && Suppliers.SelectedItem != null
                && Creators.SelectedItem != null && !string.IsNullOrWhiteSpace(Art.Text) && !string.IsNullOrWhiteSpace(maxDis.Text) && 
                !string.IsNullOrWhiteSpace(Count.Text) && !string.IsNullOrWhiteSpace(Price.Text) && !string.IsNullOrWhiteSpace(Dis.Text) && 
                !string.IsNullOrWhiteSpace(Desc.Text))
            {
                try
                {
                    float price = float.Parse(Price.Text);
                    int maxDiscount = int.Parse(maxDis.Text);
                    int count = int.Parse(Count.Text);
                    int discount = int.Parse(Dis.Text);
                    Product.Photo = imagePath;
                    if (price > 0 && maxDiscount >= 0 &&  count >= 0 && discount >= 0)
                    {
                        DialogResult = true;
                    }
                    else
                    {
                        MessageBox.Show("Числовые значения не могут быть отрицательны");
                    }
                }
                catch
                {
                    MessageBox.Show("Введены не числа", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Не все данные введены");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                Uri uri = new Uri(openFileDialog.FileName);
                BitmapImage img = new(uri);
                if (img.Width > 300 || img.Height > 300)
                {
                    MessageBox.Show("Изображение неверого размера");
                    return;
                }
                //File.Copy(System.IO.Path.Combine(projectPath, "Images", "Save"), openFileDialog.FileName);
                string destinationPath = System.IO.Path.Combine(projectPath, "Images", "Save", System.IO.Path.GetFileName(openFileDialog.FileName));
                selectedImg = img;
                imagePath = openFileDialog.SafeFileName;
                if (!File.Exists(destinationPath))
                {
                    File.Copy(openFileDialog.FileName, destinationPath);
                }
            }
        }
    }
}
