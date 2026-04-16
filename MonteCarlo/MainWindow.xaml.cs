using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MonteCarlo
{
    public partial class MainWindow : Window
    {
        private Random rnd = new Random();
        private bool running = false;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += (s, e) => PrzygotujRysunek(true);
        }

        private void ImageHost_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (running) return;
            if (RysunekCanvas.Children.Count > 0) return;
            PrzygotujRysunek();
        }

        private void PrzygotujRysunek(bool force = false)
        {
            if (!force && RysunekCanvas.Children.Count > 0) return;
            RysunekCanvas.Children.Clear();

            int size = (int)Math.Max(10, Math.Min(ImageHost.ActualWidth, ImageHost.ActualHeight));
            RysunekCanvas.Width = size;
            RysunekCanvas.Height = size;

            var circle = new Ellipse
            {
                Width = size,
                Height = size,
                Stroke = Brushes.Black,
                StrokeThickness = Math.Max(1, size / 200)
            };

            Canvas.SetLeft(circle, 0);
            Canvas.SetTop(circle, 0);
            RysunekCanvas.Children.Add(circle);
        }

        private async void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (running) return;
            if (!int.TryParse(TxtLiczba.Text, out int samples) || samples <= 0)
            {
                MessageBox.Show("Podaj poprawną liczbę losowań (liczba całkowita > 0).", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PrzygotujRysunek();
            int size = (int)RysunekCanvas.Width;
            if (size <= 0) return;

            BtnStart.IsEnabled = false;
            BtnResetuj.IsEnabled = false;
            TxtLiczba.IsEnabled = false;
            running = true;
            LblPi.Text = "PI: -";

            int inside = 0;
            int total = 0;
            int batch = Math.Max(50, samples / 200);
            double radius = size / 2.0;
            double radiusSq = radius * radius;

            await Task.Run(() =>
            {
                var buffer = new List<(int x, int y, bool hit)>();
                for (int i = 0; i < samples; i++)
                {
                    double x = rnd.NextDouble() * size;
                    double y = rnd.NextDouble() * size;
                    double dx = x - radius;
                    double dy = y - radius;
                    bool hit = (dx * dx + dy * dy) <= radiusSq;
                    if (hit) inside++;
                    total++;
                    buffer.Add(((int)x, (int)y, hit));

                    if (buffer.Count >= batch || i == samples - 1)
                    {
                        var toDraw = new List<(int x, int y, bool hit)>(buffer);
                        buffer.Clear();
                        Dispatcher.Invoke(() =>
                        {
                            foreach (var p in toDraw)
                            {
                                var dot = new Ellipse { Width = 2, Height = 2, Fill = p.hit ? Brushes.Green : Brushes.Red };
                                Canvas.SetLeft(dot, p.x);
                                Canvas.SetTop(dot, p.y);
                                RysunekCanvas.Children.Add(dot);
                            }
                            LblPi.Text = $"PI: {((double)inside / total * 4.0):F6}  (prób: {total})";
                        });
                    }
                }
            });

            running = false;
            BtnStart.IsEnabled = true;
            BtnResetuj.IsEnabled = true;
            TxtLiczba.IsEnabled = true;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (running) return;
            PrzygotujRysunek(true);
            LblPi.Text = "PI: -";
        }
    }
}