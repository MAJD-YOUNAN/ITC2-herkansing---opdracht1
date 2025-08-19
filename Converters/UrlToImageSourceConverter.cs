using System.Globalization;

namespace ITC2Wedstrijd.Converters
{
    
    public class UrlToImageSourceConverter : IValueConverter
    {
        private static readonly HttpClient _http = new HttpClient();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var url = value as string;
            if (string.IsNullOrWhiteSpace(url))
                return null;

            return new StreamImageSource
            {
                Stream = async ct =>
                {
                    try
                    {
                        var resp = await _http.GetAsync(url, ct).ConfigureAwait(false);
                        resp.EnsureSuccessStatusCode();
                        return await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                    }
                    catch
                    {
                        return null;
                    }
                }
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
