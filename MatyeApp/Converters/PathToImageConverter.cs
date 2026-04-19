using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Globalization;
using System.IO;

namespace MatyeApp.Converters
{
    public class BitmapAssetValueConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string fileName && !string.IsNullOrEmpty(fileName))
            {
                try
                {
                    string folder = fileName.StartsWith("KL") ? "Cosplay" : "Custom";

                    string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Resources", folder, fileName);
                    if (File.Exists(localPath)) return new Bitmap(localPath);

                    var uri = new Uri($"avares://MatyeApp/Assets/Resources/{folder}/{fileName}");
                    return new Bitmap(AssetLoader.Open(uri));
                }
                catch { return null; }
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => null;
    }
}