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
    /// <summary>
    /// Interaction logic for NovaZakazkaWindow.xaml
    /// </summary>
    public partial class NovaZakazkaWindow : Window
    {

        List<Zakazka> zakazky = new List<Zakazka>();
        public NovaZakazkaWindow()
        {
            InitializeComponent();


            zakazky.Add(new Zakazka(TextBox_Meno.Text,
                TextBox_TelCislo.Text,
                TextBox_Zariadenie.Text,
                TextBox_PopisPoruchy.Text,
                double.Parse(TextBox_Cena.Text)));



        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Pridat_Click(object sender, RoutedEventArgs e)
        {
            //MainWindow mainWindow = new MainWindow();
            //mainWindow.zakazky.Add(new Zakazka(TextBox_Meno.Text, TextBox_Zariadenie.Text,
            //    TextBox_PopisPoruchy.Text, double.Parse(TextBox_Cena.Text), TextBox_TelCislo.Text));
        }

        private void Button_Zrusit_Click(object sender, RoutedEventArgs e)
        {

            
        }
    }
}
