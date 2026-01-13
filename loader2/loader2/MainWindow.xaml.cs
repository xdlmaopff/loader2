using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Windows.Threading;
using System.Windows.Media.Animation;
namespace loader2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer particleTimer;
        private readonly Random random = new Random();
        private readonly List<Ellipse> particles = new List<Ellipse>();
        private readonly List<double> particleSpeeds = new List<double>();
        private bool isSpoofing = false;

        public MainWindow()
        {
            InitializeComponent();

            // Запуск загрузочной анимации
            Loaded += MainWindow_Loaded;

            // Инициализация частиц
            InitializeParticles();

            // Таймер для анимации частиц
            particleTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
            particleTimer.Tick += ParticleTimer_Tick;
            particleTimer.Start();
        }







        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Запуск анимации загрузки
            var loadingStoryboard = (Storyboard)FindResource("LoadingAnimation");
            loadingStoryboard.Completed += LoadingStoryboard_Completed;
            loadingStoryboard.Begin();
        }

        private void LoadingStoryboard_Completed(object sender, EventArgs e)
        {
            // После затухания загрузки, показать экран авторизации
            AuthScreen.Opacity = 1;
        }

        private void InitializeParticles()
        {
            // Создаем 100 частиц с различными скоростями и цветами
            for (int i = 0; i < 100; i++)
            {
                var ellipse = new Ellipse
                {
                    Width = random.Next(1, 8),
                    Height = random.Next(1, 8),
                    Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)random.Next(100, 200), (byte)random.Next(100, 200), (byte)random.Next(100, 200))),
                    Opacity = random.NextDouble() * 0.6 + 0.2
                };
                double speed = random.NextDouble() * 1.5 + 0.3; // Скорость от 0.3 до 1.8
                Canvas.SetLeft(ellipse, random.Next(0, 900));
                Canvas.SetTop(ellipse, random.Next(0, 600));
                ParticleCanvas.Children.Add(ellipse);
                particles.Add(ellipse);
                particleSpeeds.Add(speed);
            }
        }

        private void ParticleTimer_Tick(object sender, EventArgs e)
        {
            // Анимируем частицы: движение вверх с различными скоростями, с wrap around
            for (int i = 0; i < particles.Count; i++)
            {
                var particle = particles[i];
                double speed = particleSpeeds[i];
                double top = Canvas.GetTop(particle);
                top -= speed;
                if (top < -10)
                {
                    top = 610;
                    Canvas.SetLeft(particle, random.Next(0, 900));
                }
                Canvas.SetTop(particle, top);
            }
        }

        private async void ActivateButton_Click(object sender, RoutedEventArgs e)
        {
            string key = KeyTextBox.Text.Trim();
            try
            {
                if (await api.KeyAuthApp.redeem(key))
                {
                    // Переход к спуфферу
                    var storyboard = (Storyboard)FindResource("FadeToSpoofer");
                    storyboard.Begin();
                    ErrorText.Visibility = Visibility.Collapsed;
                }
                else
                {
                    ErrorText.Text = "INVALID KEY";
                    ErrorText.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("403") || ex.Message.Contains("Forbidden"))
                {
                    ErrorText.Text = "Доступ запрещен. Поскольку вы в России, keyauth.cc может быть заблокирован. Попробуйте использовать VPN или прокси.";
                }
                else if (ex.Message.Contains("timeout") || ex.Message.Contains("canceled"))
                {
                    ErrorText.Text = "Таймаут запроса. Проверьте подключение к интернету или используйте VPN для доступа к keyauth.cc.";
                }
                else
                {
                    ErrorText.Text = "Error: " + ex.Message;
                }
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private async void SpoofDisk_Click(object sender, RoutedEventArgs e)
        {
            if (isSpoofing) return;
            isSpoofing = true;
            SpoofDisk.IsEnabled = false;
            SpoofMotherboard.IsEnabled = false;
            SpoofMacIp.IsEnabled = false;
            CheckSerials.IsEnabled = false;
            await SimulateSpoof("Disk Spoofed!");
        }

        private async void SpoofMotherboard_Click(object sender, RoutedEventArgs e)
        {
            if (isSpoofing) return;
            isSpoofing = true;
            SpoofDisk.IsEnabled = false;
            SpoofMotherboard.IsEnabled = false;
            SpoofMacIp.IsEnabled = false;
            CheckSerials.IsEnabled = false;
            await SimulateSpoof("Motherboard Spoofed!");
        }

        private async void SpoofMacIp_Click(object sender, RoutedEventArgs e)
        {
            if (isSpoofing) return;
            isSpoofing = true;
            SpoofDisk.IsEnabled = false;
            SpoofMotherboard.IsEnabled = false;
            SpoofMacIp.IsEnabled = false;
            CheckSerials.IsEnabled = false;
            await SimulateSpoof("MAC & IP Spoofed!");
        }

        private async void CheckSerials_Click(object sender, RoutedEventArgs e)
        {
            if (isSpoofing) return;
            isSpoofing = true;
            SpoofDisk.IsEnabled = false;
            SpoofMotherboard.IsEnabled = false;
            SpoofMacIp.IsEnabled = false;
            CheckSerials.IsEnabled = false;
            await SimulateSpoof("Serials Checked!");
            MessageBox.Show("HWID: ABC123-DEF456-GHI789\nDisk Serial: WD-12345678\nMAC: 00:11:22:33:44:55\nIP: 192.168.1.100", "Serials Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task SimulateSpoof(string message)
        {
            StatusText.Text = $"Performing {message.ToLower()}...";
            StatusText.Visibility = Visibility.Visible;
            SpoofProgress.Visibility = Visibility.Visible;
            SpoofProgress.Value = 0;

            // Имитация прогресса
            for (int i = 0; i <= 100; i++)
            {
                SpoofProgress.Value = i;
                await Task.Delay(10);
            }

            SpoofProgress.Visibility = Visibility.Collapsed;
            StatusText.Text = message;
            await Task.Delay(1000); // Показать результат на секунду
            StatusText.Visibility = Visibility.Collapsed;
            isSpoofing = false;
            SpoofDisk.IsEnabled = true;
            SpoofMotherboard.IsEnabled = true;
            SpoofMacIp.IsEnabled = true;
            CheckSerials.IsEnabled = true;
        }





        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
