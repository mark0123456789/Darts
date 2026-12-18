using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.Remoting;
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

namespace Darts
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        private async Task LoadPlayers()
        {
            try
            {
                var json = await client.GetFromJsonAsync<List<Darts_Player>>(url);
                dataGridPlayers.ItemsSource = json;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading players: {ex.Message}");
            }
        }

        private void Kijelöles(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dataGridPlayers.SelectedItem is Darts_Player)
                {
                    Darts_Player selectedPlayer = (Darts_Player)dataGridPlayers.SelectedItem;
                    imageLogo.Source = new BitmapImage(new Uri(selectedPlayer.image_url));
                    labelPlayers.Content = selectedPlayer.name;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying player details: {ex.Message}");
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Darts_Player newPlayer = new Darts_Player(-1, "Anyad", "1960-08-10", 16, " https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTlmCLrzMrVlyIwj1fXqyZwDYHDt4zGj_t-WTTUt1BmUA&s=10", " https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTlmCLrzMrVlyIwj1fXqyZwDYHDt4zGj_t-WTTUt1BmUA&s=10");
                var r = await client.PostAsJsonAsync(url, newPlayer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding player: {ex.Message}");
            }
            LoadPlayers();
        }

        private async void Button_Click_02(object sender, RoutedEventArgs e)
        {
            try { 
                Darts_Player selectedPlayer = dataGridPlayers.SelectedItem as Darts_Player;
                var r = await client.DeleteAsync($"{url}/{selectedPlayer.id}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting player: {ex.Message}");
            }
            LoadPlayers();
        }

        private async void Button_Click_03(object sender, RoutedEventArgs e)
        {
            try
            {
                Darts_Player selectedPlayer = dataGridPlayers.SelectedItem as Darts_Player;
                var r = await client.PutAsJsonAsync($"{url}/{selectedPlayer.id}", selectedPlayer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating player: {ex.Message}");
            }
            LoadPlayers();
        }
    }
}
