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
            string rodzaj = "Produkt"; //póki co ustawiamy na "Produkt", później można dodać wybór rodzaju produktu
            string nazwa = NowyNazwaTextBox.Text;
            double cena = double.Parse(NowyCenaTextBox.Text);
            int ilosc = int.Parse(NowyIloscTextBox.Text);
            string kategoria = (NowyKategoriaComboBox.SelectedItem as ComboBoxItem).Content as string ?? "";

            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
            LiczbaProduktowTextBlock.Text = produkty.Count.ToString();
            WartoscProduktowTextBlock.Text = Magazyn.WartoscMagazynu(produkty).ToString("F2") + " zł";
            // praca samodzielna: dodaj walidację danych wprowadzanych przez użytkownika,
            // np. sprawdzenie czy cena i ilość są liczbami dodatnimi, czy nazwa nie jest pusta itp.
            //sygnalizuj błędy przez messagebox
        }
    }
}