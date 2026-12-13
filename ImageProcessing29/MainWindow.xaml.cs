using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace ImageProcessing29_1
{
    public partial class MainWindow : Window
    {
        WriteableBitmap original;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Открытие изображения
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.bmp;*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                BitmapImage image = new BitmapImage(
                    new Uri(dialog.FileName));

                FormatConvertedBitmap converted =
                    new FormatConvertedBitmap(
                        image, PixelFormats.Bgra32, null, 0);

                original = new WriteableBitmap(converted);

                OriginalImage.Source = original;
                ResultImage.Source = null;
            }
        }

        // Получение пикселей
        private byte[] GetPixels()
        {
            int stride = original.PixelWidth * 4;
            byte[] pixels = new byte[stride * original.PixelHeight];

            original.CopyPixels(pixels, stride, 0);

            return pixels;
        }

        // Вывод результата
        private void ShowResult(byte[] pixels)
        {
            WriteableBitmap result = new WriteableBitmap(
                original.PixelWidth,
                original.PixelHeight,
                96, 96,
                PixelFormats.Bgra32,
                null);

            result.WritePixels(
                new Int32Rect(0, 0,
                original.PixelWidth,
                original.PixelHeight),
                pixels,
                original.PixelWidth * 4,
                0);

            ResultImage.Source = result;
        }

        // Проверка изображения
        private bool CheckImage()
        {
            if (original == null)
            {
                MessageBox.Show("Сначала откройте изображение.");
                return false;
            }

            return true;
        }

        // Красный канал
        private void Red_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckImage()) return;

            byte[] pixels = GetPixels();

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = 0;       
                pixels[i + 1] = 0;   
                                     
            }

            ShowResult(pixels);
        }

        // Зелёный канал
        private void Green_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckImage()) return;

            byte[] pixels = GetPixels();

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = 0;       
                                     
                pixels[i + 2] = 0;   
            }

            ShowResult(pixels);
        }

        // Синий канал
        private void Blue_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckImage()) return;

            byte[] pixels = GetPixels();

            for (int i = 0; i < pixels.Length; i += 4)
            {
                
                pixels[i + 1] = 0;   
                pixels[i + 2] = 0;  
            }

            ShowResult(pixels);
        }


        // Разделение изображения на четыре части
        private void Four_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckImage()) return;

            int width = original.PixelWidth;
            int height = original.PixelHeight;

            byte[] source = GetPixels();
            byte[] result = new byte[source.Length];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int i = (y * width + x) * 4;

                    byte blue = source[i];
                    byte green = source[i + 1];
                    byte red = source[i + 2];

                    if (x < width / 2 && y < height / 2)
                    {
                       
                        result[i] = 0;
                        result[i + 1] = 0;
                        result[i + 2] = red;
                    }
                    else if (x >= width / 2 && y < height / 2)
                    {
                        
                        result[i] = 0;
                        result[i + 1] = green;
                        result[i + 2] = 0;
                    }
                    else if (x < width / 2 && y >= height / 2)
                    {
                        
                        result[i] = blue;
                        result[i + 1] = 0;
                        result[i + 2] = 0;
                    }
                    else
                    {
                        
                        byte gray = (byte)(0.299 * red +
                                           0.587 * green +
                                           0.114 * blue);

                        result[i] = gray;
                        result[i + 1] = gray;
                        result[i + 2] = gray;
                    }

                    result[i + 3] = 255;
                }
            }

            ShowResult(result);
        }

        // Негатив
        private void Negative_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckImage()) return;

            byte[] pixels = GetPixels();

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = (byte)(255 - pixels[i]);
                pixels[i + 1] = (byte)(255 - pixels[i + 1]);
                pixels[i + 2] = (byte)(255 - pixels[i + 2]);
            }

            ShowResult(pixels);
        }
    }
}