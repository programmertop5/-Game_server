using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GameClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGames();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadGames();
        }

        private string SendCommand(string command)
        {
            try
            {
                using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 3000));

                byte[] data = Encoding.UTF8.GetBytes(command);
                socket.Send(data);

                byte[] buffer = new byte[65536];
                int bytesRead = socket.Receive(buffer);
                return Encoding.UTF8.GetString(buffer, 0, bytesRead);
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        private void LoadGames()
        {
            try
            {
                string json = SendCommand(JsonSerializer.Serialize(new { command = "get_games", data = "" }));

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var games = JsonSerializer.Deserialize<List<Game>>(json, options) ?? new List<Game>();

                gamesPanel.Children.Clear();
                foreach (var game in games)
                {
                    gamesPanel.Children.Add(CreateGameCard(game));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}");
            }
        }

        private void btnAddGame_Click(object sender, RoutedEventArgs e)
        {
            double p = 0;
            int y = 2024;
            double.TryParse(txtPrice.Text, out p);
            int.TryParse(txtYear.Text, out y);

            var commandObj = new
            {
                command = "add_game",
                data = new 
                {
                    Name = txtName.Text,
                    Description = txtDesc.Text,
                    Price = p,
                    YearOfRelease = y
                }
            };

            string jsonCommand = JsonSerializer.Serialize(commandObj);
            string response = SendCommand(jsonCommand);

            if (response == "ok")
            {
                LoadGames();
                txtName.Clear(); txtDesc.Clear(); txtPrice.Clear(); txtYear.Clear();
            }
            else
            {
                MessageBox.Show("Ошибка: " + response);
            }
        }

        private Border CreateGameCard(Game game)
        {
            var card = new Border
            {
                Width = 200,
                Height = 280,
                Margin = new Thickness(10),
                Background = new SolidColorBrush(Color.FromRgb(108, 63, 199)),
                CornerRadius = new CornerRadius(10),
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            stack.Children.Add(new TextBlock
            {
                Text = game.Name,
                Foreground = Brushes.White,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                TextWrapping = TextWrapping.Wrap
            });

            stack.Children.Add(new TextBlock
            {
                Text = game.Description,
                Foreground = Brushes.Pink,
                FontSize = 11,
                Height = 40,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 0)
            });

            stack.Children.Add(new TextBlock
            {
                Text = $"{game.Price} грн",
                Foreground = Brushes.Orange,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 10, 0, 0)
            });

            var btnDelete = new Button
            {
                Content = "Видалити",
                Background = Brushes.Crimson,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 15, 0, 0),
                Padding = new Thickness(5),
                Tag = game.Id
            };

            btnDelete.Click += (s, e) =>
            {
                int id = (int)((Button)s).Tag;
                string response = SendCommand(JsonSerializer.Serialize(new { command = "delete_product", data = id }));

                if (response == "ok")
                {
                    LoadGames();
                }
                else
                {
                    MessageBox.Show("Не вдалося видалити: " + response);
                }
            };

            stack.Children.Add(btnDelete);

            card.Child = stack;
            return card;
        }
    }

    public class Game
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int YearOfRelease { get; set; }
    }
}