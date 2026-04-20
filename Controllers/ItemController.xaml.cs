using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
using Train.Models;

namespace Train.Controllers
{
    /// <summary>
    /// Interaction logic for ItemController.xaml
    /// </summary>
    public partial class ItemController : UserControl
    {
        string projectPath = System.IO.Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        public ItemController(Product product)
        {
            InitializeComponent();
            DataContext = product;
            try
            {
                string path = "";
                if (string.IsNullOrEmpty(product.Photo))
                {
                    path = System.IO.Path.Combine(projectPath, "Images", "Defaults", "picture.png");
                }
                else
                {
                    path = System.IO.Path.Combine(projectPath, "Images", "Save", product.Photo);
                }
                Uri uri = new Uri(path);
                BitmapImage img = new(uri);
                Photo.Source = img;
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"{ex.Message}");
            }
            if (product.Discount > 0)
            {
                Color color = (Color)ColorConverter.ConvertFromString("#73f6ff");
                SolidColorBrush brush = new SolidColorBrush(color);
                DiscountBox.Background = brush;
                SolidColorBrush brush1 = new SolidColorBrush(Colors.Green);
                DisBox.Foreground = brush1;
                OldPrice.TextDecorations.Add(TextDecorations.Strikethrough);
                SolidColorBrush red = new SolidColorBrush(Colors.Red);
                OldPrice.Foreground = red;
                NewPrice.Text = $"{product.Price - (product.Price * product.Discount / 100)}";
            }
            if (product.Count == 0)
            {
                Color color = (Color)ColorConverter.ConvertFromString("#fc7c84");
                SolidColorBrush brush = new SolidColorBrush(color);
                CountBox.Foreground = brush;
            }
        }
        
    }
}
