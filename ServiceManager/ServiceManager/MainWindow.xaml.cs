using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ServiceManager
{
    public partial class MainWindow : Window
    {
        List<Zakazka> zakazky = new List<Zakazka>();

        public MainWindow()
        {
            InitializeComponent();

            zakazky.Add(new Zakazka("Peter", "Notebook", "Rozbitý displej", 120));
            zakazky.Add(new Zakazka("Martin", "PlayStation 5", "Prehrievanie", 65));
            zakazky.Add(new Zakazka("Tomáš", "iPhone", "Výmena batérie", 45));

            lbZakazky.ItemsSource = zakazky;
        }

        private void lbZakazky_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbZakazky.SelectedItem != null)
            {
                Zakazka z = (Zakazka)lbZakazky.SelectedItem;

                lblZakaznik.Content = z.Zakaznik;
                lblZariadenie.Content = z.Zariadenie;
                lblPorucha.Content = z.Porucha;
                lblCena.Content = z.Cena + " €";
            }
        }
    }
}
