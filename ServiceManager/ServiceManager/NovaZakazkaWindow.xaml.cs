
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ServiceManager
{

    public partial class NovaZakazkaWindow : Window
    {

        public Zakazka Vysledok { get; private set; }
        private Zakazka upravit;
        public NovaZakazkaWindow()
        {
            InitializeComponent();
        }

        
        public NovaZakazkaWindow(Zakazka z)
        {
            InitializeComponent();

            upravit = z;

            TextBox_Meno.Text = z.Zakaznik;
            TextBox_TelCislo.Text = z.Telefon;
            TextBox_Zariadenie.Text = z.Zariadenie;
            TextBox_PopisPoruchy.Text = z.Porucha;
            TextBox_Cena.Text = z.Cena.ToString();

            Title = "Upraviť zákazku";
        }









        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }





        private void Button_Pridat_Click(object sender, RoutedEventArgs e)
        {
            if (TextBox_Meno.Text == "" ||
       TextBox_TelCislo.Text == "" ||
       TextBox_Zariadenie.Text == "" ||
       TextBox_PopisPoruchy.Text == "" ||
       TextBox_Cena.Text == "")
            {
                MessageBox.Show("Vyplň všetky údaje.");
                return;
            }

            double cena;

            if (double.TryParse(TextBox_Cena.Text, out cena) == false || cena < 0)
            {
                MessageBox.Show("Zadaj správne cenu.");
                return;
            }

            if (upravit != null)
            {

                upravit.Zakaznik = TextBox_Meno.Text;
                upravit.Telefon = TextBox_TelCislo.Text;
                upravit.Zariadenie = TextBox_Zariadenie.Text;
                upravit.Porucha = TextBox_PopisPoruchy.Text;
                upravit.Cena = cena;
            }
            else
            {

                Vysledok = new Zakazka(
                    TextBox_Meno.Text,
                    TextBox_Zariadenie.Text,
                    TextBox_PopisPoruchy.Text,
                    cena,
                    TextBox_TelCislo.Text
                );
            }

            DialogResult = true;
            Close();
        }


        private void Button_Zrusit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Naozaj chcete zrušiť zakázku?", "Zrušenie", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }

        }
    }
}
