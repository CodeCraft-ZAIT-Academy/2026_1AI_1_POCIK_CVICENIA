using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Cvicenie_Pizza
{
    /// <summary>A window for adding ingredient images to a pizza.</summary>
    public partial class MainWindow : Window
    {
        public pizza MyPizza { get; set; } = new pizza();
        public pizza OrderPizza { get; set; } = new pizza();
        private const string MushroomImage = "mushroom.png";
        private const string OliveImage = "olive.png";
        private const string HamImage = "ham.png";
        private readonly Random random = new Random();

        /// <summary>Initializes the window.</summary>
        public MainWindow()
        {
            InitializeComponent();
            GeneratePizza();
            UpdateUI();
        }






        public void GeneratePizza()
        {

            Label_Sunka.Content = OrderPizza.Ham.ItemCount = random.Next(2, 11);
            Label_Olivy.Content = OrderPizza.Olive.ItemCount= random.Next(1, 6);
            Label_Sampiony.Content = OrderPizza.Mushroom.ItemCount = random.Next(0, 4);


            UpdateUI();

        }

        public void UpdateUI()
        {

        }

        /// <summary>Adds mushrooms.</summary>
        private void Mushrooms_Click(object sender, RoutedEventArgs e)
        {
            AddImage(MushroomImage);

            MyPizza.Mushroom.ItemCount++;

        }

        /// <summary>Adds olives.</summary>
        private void Olives_Click(object sender, RoutedEventArgs e)
        {
            AddImage(OliveImage);
            MyPizza.Olive.ItemCount++;

        }

        /// <summary>Adds ham.</summary>
        private void Ham_Click(object sender, RoutedEventArgs e)
        {
            AddImage(HamImage);
            MyPizza.Ham.ItemCount++;

        }

        /// <summary>Displays an ingredient image at a random position on the pizza.</summary>
        private void AddImage(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Images", fileName);
            if (!File.Exists(path))
            {
                MessageBox.Show("Image not found: " + path);
                return;
            }

            Image image = new Image();
            image.Source = new BitmapImage(new Uri(path));
            image.Width = 50;
            image.Height = 50;

            double angle = random.NextDouble() * 2 * Math.PI;
            double distance = random.NextDouble() * 170;
            double x = 210 + Math.Cos(angle) * distance - 25;
            double y = 210 + Math.Sin(angle) * distance - 25;
            Canvas.SetLeft(image, x);
            Canvas.SetTop(image, y);
            pizzaCanvas.Children.Add(image);
        }

        private void CleanPizza_Click(object sender, RoutedEventArgs e)
        {
            while (pizzaCanvas.Children.Count > 1)
            {
                pizzaCanvas.Children.RemoveAt(pizzaCanvas.Children.Count - 1);
            }
        }

        private void Button_OdovzdajPizzu_Click(object sender, RoutedEventArgs e)
        {
            if (MyPizza.Ham.ItemCount == OrderPizza.Ham.ItemCount && MyPizza.Mushroom.ItemCount == OrderPizza.Mushroom.ItemCount && MyPizza.Olive.ItemCount == OrderPizza.Olive.ItemCount )
            {
                MessageBox.Show("Spravne");
                Label_HotovePizze.Content = + 1;
            }

            else if(MyPizza.Ham.ItemCount > OrderPizza.Ham.ItemCount && MyPizza.Mushroom.ItemCount > OrderPizza.Mushroom.ItemCount && MyPizza.Olive.ItemCount > OrderPizza.Olive.ItemCount)
            {
                MessageBox.Show("Mas toho vela");
                Label_Fail.Content = + 1;
            }

            else
            {
                MessageBox.Show("Zle");
                Label_Fail.Content = +1;
            }


            while (pizzaCanvas.Children.Count > 1)
            {
                pizzaCanvas.Children.RemoveAt(pizzaCanvas.Children.Count - 1);
            }



            GeneratePizza();
            UpdateUI();








        }
    }
}