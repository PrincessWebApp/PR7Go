using System;
using Mylibrary;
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

namespace PR72025
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Builder _builder = new Builder();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnWallpaper_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Пример параметров для PasteWallpaper
                double roomWidth = 4.0;
                double roomLength = 5.0;
                double roomHeight = 2.7;
                double windowWidth = 1.5;
                double windowHeight = 1.2;
                double doorWidth = 0.9;
                double doorHeight = 2.0;
                double wallpaperWidth = 0.5;

                int rolls = _builder.PasteWallpaper(roomWidth, roomLength, roomHeight,
                                                    windowWidth, windowHeight,
                                                    doorWidth, doorHeight,
                                                    wallpaperWidth);

                txtOutput.Text = $"Для комнаты {roomWidth}x{roomLength}x{roomHeight} м нужно {rolls} рулонов обоев (ширина рулона {wallpaperWidth} м).";
            }
            catch (Exception ex)
            {
                txtOutput.Text = "Ошибка: " + ex.Message;
            }
        }

        private void btnLinoleum_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Пример параметров для LayLinoleum
                double roomWidth = 4.0;
                double roomLength = 5.0;
                double linoleumWidth = 2.5;

                double meters = _builder.LayLinoleum(roomWidth, roomLength, linoleumWidth);

                txtOutput.Text = $"Для покрытия пола {roomWidth}x{roomLength} м линолеумом шириной {linoleumWidth} м требуется {meters} метров с запасом.";
            }
            catch (Exception ex)
            {
                txtOutput.Text = "Ошибка: " + ex.Message;
            }
        }
        private void btnPaint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Пример параметров для CeilingPainting
                double roomWidth = 4.0;
                double roomLength = 5.0;
                double paintConsumption = 0.1; // л/м²
                double canVolume = 2.5; // л

                int cans = _builder.CeilingPainting(roomWidth, roomLength, paintConsumption, canVolume);

                txtOutput.Text = $"Для покраски потолка {roomWidth}x{roomLength} м нужно {cans} банок краски объёмом {canVolume} л.";
            }
            catch (Exception ex)
            {
                txtOutput.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}