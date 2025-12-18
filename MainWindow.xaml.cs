using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace DateBaseTechnology._2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Phone> phones;
        public MainWindow()
        {
            InitializeComponent();

            phones = new List<Phone>
            {
                new Phone { company = "Apple", title = "iPhone 10", price = 580000 },
                new Phone { company = "Xiaomi", title = "Redmi Note 10S", price = 28000},
                new Phone { company = "Apple", title = "iPhone 12Pro Max Super Idol", price = 158000},
                new Phone { company = "Nokia", title = "3310", price = 800}
            };

            mainListBox.ItemsSource = phones;
        }


        private void AddButtton_Click(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                phones.Add(new Phone
                {

                    company = companyView.Text,
                    title = titleView.Text,
                    price = Convert.ToDecimal(priceView.Text)

                });
                
                mainListBox.ItemsSource = null;
                mainListBox.ItemsSource = phones;

            });
        }

        private void RemoveButtonClick(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                phones.Remove(mainListBox.SelectedItem as Phone);

                mainListBox.ItemsSource = null;
                mainListBox.ItemsSource = phones;
            });
        }
    }
}