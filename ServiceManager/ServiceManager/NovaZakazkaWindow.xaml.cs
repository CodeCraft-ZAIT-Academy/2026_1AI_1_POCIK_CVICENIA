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

        public NovaZakazkaWindow()
        {
            InitializeComponent();
            { 
            }
        }

            
           
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        

        private void Button_Pridat_Click(object sender, RoutedEventArgs e)
        {
            if (TextBox_Meno.Text == "" || TextBox_TelCislo.Text == "" || TextBox_Zariadenie.Text == "" || TextBox_PopisPoruchy.Text == "" || TextBox_Cena.Text == "")
            {
                MessageBox.Show("Vyplň všetky údaje!");
                return;
            }


            double cena;

            if (double.TryParse(TextBox_Cena.Text, out cena) == false || cena < 0)
            {
                MessageBox.Show("Zadaj správnu cenu!");
                return;
            }

            Vysledok = new Zakazka(
                TextBox_Meno.Text,
                TextBox_Zariadenie.Text,
                TextBox_PopisPoruchy.Text,
                cena,
                TextBox_TelCislo.Text
            );

            DialogResult = true;
            Close();
        }


        private void Button_Zrusit_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
           MessageBox.Show("Naozaj chcete zrušiť zakázku?","Zrušenie", MessageBoxButton.YesNo);
           

        }
    }
}
