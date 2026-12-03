using KatalogProduktow4L.Core;
using System.Collections.ObjectModel;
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

namespace KatalogProduktow4L.Desktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();
            produkty = new ObservableCollection<Produkt>
            {
                new Podzespol {Nazwa = "Procesor Intel Core i9", Producent= "Intel" , Cena = 1500, Kategoria = "Podzespoły", Ilosc = 10},
                new Akcesorium {Nazwa = "Myszka Logitech", Cena = 100, Kategoria = "Akcesoria", Ilosc = 50, Kolor="Czarny"},
                new Usluga {Nazwa = "Instalacja systemu Windows", Cena = 200, Kategoria = "Usługi"}
            };
            ProduktyListBox.ItemsSource = produkty;
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = Magazyn.WartoscMagazynu(produkty).ToString("F2") + " zł";
        }

        private void ProduktyListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            KolorPanel.Visibility = Visibility.Collapsed;
            ProducentPanel.Visibility = Visibility.Collapsed;

            if(ProduktyListBox.SelectedItem is Podzespol)
            {
                ProducentPanel.Visibility = Visibility.Visible;
            }
            else if (ProduktyListBox.SelectedItem is Akcesorium )
            {
                KolorPanel.Visibility = Visibility.Visible;
            }
        }

        private void NowyProduktButton_Click(object sender, RoutedEventArgs e)
        {
            //pobierzmy dane z pól tekstowych
            string nazwa = NowyNazwaTextBox.Text;
            if(!double.TryParse(NowyCenaTextBox.Text, out double cena) || cena <= 0)
            {
                MessageBox.Show("Cena musi być liczbą dodatnią.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(!int.TryParse(NowyIloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                MessageBox.Show("Ilość musi być liczbą nieujemną.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (NowyKategoriaComboBox.SelectedItem == null)
            {
                MessageBox.Show("Proszę wybrać kategorię.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string kategoria = (NowyKategoriaComboBox.SelectedItem as ComboBoxItem).Content as string ?? "";
         
            if(NowyRodzajRadioButtonAkcesorium.IsChecked ?? false)
                produkty.Add(new Akcesorium { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
            else if(NowyRodzajRadioButtonPodzespol.IsChecked ?? false)
                produkty.Add(new Podzespol { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
            else if(NowyRodzajRadioButtonUsluga.IsChecked ?? false)
                produkty.Add(new Usluga { Nazwa = nazwa, Cena = cena, Kategoria = kategoria });
            else //jeżeli nic nie zaznaczysz to zrobi generyczny produkt
                produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
            
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = Magazyn.WartoscMagazynu(produkty).ToString("F2") + " zł";
        }

        private void NowyRodzajRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            //wyłączamy oba panele, a w zależności od zaznaczonego radiobuttona włączamy odpowiedni
            NowyKolorPanel.Visibility = Visibility.Collapsed;
            NowyProducentPanel.Visibility = Visibility.Collapsed;
            if(NowyRodzajRadioButtonPodzespol.IsChecked ?? false)
            {
                NowyProducentPanel.Visibility = Visibility.Visible;
            }
            if (NowyRodzajRadioButtonAkcesorium.IsChecked ?? false)
            {
                NowyKolorPanel.Visibility = Visibility.Visible;
            }
        }
    }
}