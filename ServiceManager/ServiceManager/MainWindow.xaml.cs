using System.Collections.Generic;
using System.Security;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ServiceManager
{
    public partial class MainWindow : Window
    {
        List<Zakazka> zakazky = new List<Zakazka>();

        public MainWindow()
        {
            InitializeComponent();

            zakazky.Add(new Zakazka("Peter", "Notebook",
                "Rozbitý displej", 120, "0900000001"));

            zakazky.Add(new Zakazka("Martin", "PlayStation 5",
                "Prehrievanie", 65, "0900000002"));

            zakazky.Add(new Zakazka("Tomáš", "iPhone",
                "Výmena batérie", 45, "0900000003"));

            zakazky.Add(new Zakazka("Michal", "Xbox",
                "Pokazené HDMI", 80, "0900000004"));

            zakazky.Add(new Zakazka("Jana", "Tablet",
                "Nefunguje dotyk", 90, "0900000005"));

            zakazky.Add(new Zakazka("Lucia", "Monitor",
                "Nefunguje obraz", 70, "0900000006"));

            lbZakazky.ItemsSource = zakazky;

            lblPocet.Content = "Počet zákaziek: " + zakazky.Count;
        }

        private void lbZakazky_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ZobrazDetail();
        }
        private void ZobrazDetail()
        {
            if (lbZakazky.SelectedItem != null)
            {
                Zakazka z = (Zakazka)lbZakazky.SelectedItem;

                lblZakaznik.Content = z.Zakaznik;
                lblZariadenie.Content = z.Zariadenie;
                lblPorucha.Content = z.Porucha;
                lblCena.Content = z.Cena + " €";
                lblTelefon.Content = z.Telefon;

                if (z.Hotovo == true)
                {
                    lblHotovo.Content = "Dokončená";
                    lblHotovo.Foreground = Brushes.Green;
                }
                else
                {
                    lblHotovo.Content = "Nedokončená";
                    lblHotovo.Foreground = Brushes.Red;
                }
            }
            else
            {
                lblZakaznik.Content = "–";
                lblZariadenie.Content = "–";
                lblPorucha.Content = "–";
                lblCena.Content = "–";
                lblTelefon.Content = "–";
                lblHotovo.Content = "–";
                lblHotovo.Foreground = Brushes.Black;
            }
        }

        private void btnDokoncit_Click(
            object sender, RoutedEventArgs e)
        {
            if (lbZakazky.SelectedItem != null)
            {
                Zakazka z = (Zakazka)lbZakazky.SelectedItem;

                z.Hotovo = true;

                ZobrazDetail();
            }
        }

        private void btnOdstranit_Click(
            object sender, RoutedEventArgs e)
        {
            if (lbZakazky.SelectedItem != null)
            {
                Zakazka z = (Zakazka)lbZakazky.SelectedItem;

                zakazky.Remove(z);

                lbZakazky.Items.Refresh();

                lblPocet.Content = "Počet zákaziek: " + zakazky.Count;

                ZobrazDetail();
            }
        }

        private void Button_NovaZakazka_Click(object sender, RoutedEventArgs e)
        {
            NovaZakazkaWindow okno = new NovaZakazkaWindow();

            if (okno.ShowDialog() == true)
            {
                Zakazka nova = okno.Vysledok;
                zakazky.Add(nova);
                lbZakazky.Items.Refresh();
                lblPocet.Content = "Počet zákaziek: " + zakazky.Count;
                lbZakazky.SelectedItem = nova;
            }
        }



        private void Button_Upravit_Click(object sender, RoutedEventArgs e)
        {
            if (lbZakazky.SelectedItem != null)
            {
                Zakazka z = (Zakazka)lbZakazky.SelectedItem;

                NovaZakazkaWindow okno = new NovaZakazkaWindow(z);

                if (okno.ShowDialog() == true)
                {
                   
                    lbZakazky.Items.Refresh();
                    ZobrazDetail();
                }
            }
            else
            {
                MessageBox.Show("Najskôr vyber zákazku.");
            }
        

        }
    }
}

