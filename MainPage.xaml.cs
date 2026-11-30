using System;
using System.Net.Http;
using Windows.Data.Json;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.Xaml.Shapes;

namespace wiather
{
    public sealed partial class MainPage : Page
    {
        private static readonly HttpClient Client = new HttpClient();

        public MainPage()
        {
            this.InitializeComponent();
            Loaded += MainPage_Loaded;
        }

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadWeather("Курган");
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string city = CityBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(city))
            {
                StatusText.Text = "Введи название города";
                return;
            }

            await LoadWeather(city);
        }

        private async System.Threading.Tasks.Task LoadWeather(string city)
        {
            try
            {
                StatusText.Text = "Ищем город...";
                ForecastPanel.Children.Clear();

                string encodedCity = Uri.EscapeDataString(city);

                string geoUrl =
                    "https://geocoding-api.open-meteo.com/v1/search?name=" +
                    encodedCity + "&count=1&language=ru&format=json";

                string geoResponse = await Client.GetStringAsync(new Uri(geoUrl));
                JsonObject geoJson = JsonObject.Parse(geoResponse);

                if (!geoJson.ContainsKey("results"))
                {
                    StatusText.Text = "Город не найден";
                    return;
                }

                JsonArray results = geoJson.GetNamedArray("results");

                if (results.Count == 0)
                {
                    StatusText.Text = "Город не найден";
                    return;
                }

                JsonObject place = results.GetObjectAt(0);

                double latitude = place.GetNamedNumber("latitude");
                double longitude = place.GetNamedNumber("longitude");

                string cityName = place.GetNamedString("name");

                CityText.Text = cityName;
                StatusText.Text = "Получаем погоду...";

                string weatherUrl =
                    "https://api.open-meteo.com/v1/forecast" +
                    "?latitude=" + latitude.ToString(
                        System.Globalization.CultureInfo.InvariantCulture) +
                    "&longitude=" + longitude.ToString(
                        System.Globalization.CultureInfo.InvariantCulture) +
                    "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m" +
                    "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
                    "&timezone=auto";

                string weatherResponse =
                    await Client.GetStringAsync(new Uri(weatherUrl));

                JsonObject weather = JsonObject.Parse(weatherResponse);

                JsonObject current = weather.GetNamedObject("current");

                double temperature =
                    current.GetNamedNumber("temperature_2m");

                double feels =
                    current.GetNamedNumber("apparent_temperature");

                double humidity =
                    current.GetNamedNumber("relative_humidity_2m");

                double wind =
                    current.GetNamedNumber("wind_speed_10m");

                int code = (int)current.GetNamedNumber("weather_code");

                TemperatureText.Text =
                    Math.Round(temperature) + "°";

                FeelsText.Text =
                    Math.Round(feels) + "°";

                HumidityText.Text =
                    Math.Round(humidity) + "%";

                WindText.Text =
                    Math.Round(wind) + " км/ч";

                DescriptionText.Text = DescribeWeather(code);

                LoadForecast(weather);

                StatusText.Text = "Обновлено: " +
                    DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                StatusText.Text = "Ошибка: " + ex.Message;
            }
        }

        private void LoadForecast(JsonObject weather)
        {
            JsonObject daily = weather.GetNamedObject("daily");

            JsonArray dates = daily.GetNamedArray("time");
            JsonArray codes = daily.GetNamedArray("weather_code");
            JsonArray maxTemps =
                daily.GetNamedArray("temperature_2m_max");
            JsonArray minTemps =
                daily.GetNamedArray("temperature_2m_min");

            for (uint i = 0; i < dates.Count; i++)
            {
                string date = dates.GetStringAt(i);

                int code = (int)codes.GetNumberAt(i);

                double max = maxTemps.GetNumberAt(i);
                double min = minTemps.GetNumberAt(i);

                Border card = new Border
                {
                    Background = new SolidColorBrush(
                        Color.FromArgb(255, 32, 33, 42)),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(14),
                    Margin = new Thickness(0, 0, 0, 4)
                };

                Grid grid = new Grid();
                grid.ColumnDefinitions.Add(
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(
                    new ColumnDefinition { Width = GridLength.Auto });

                TextBlock day = new TextBlock
                {
                    Text = date + "   " + DescribeWeather(code),
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 14,
                    VerticalAlignment = VerticalAlignment.Center
                };

                TextBlock temps = new TextBlock
                {
                    Text = Math.Round(max) + "° / " + Math.Round(min) + "°",
                    Foreground = new SolidColorBrush(
                        Color.FromArgb(255, 197, 197, 208)),
                    FontSize = 16,
                    VerticalAlignment = VerticalAlignment.Center
                };

                Grid.SetColumn(temps, 1);

                grid.Children.Add(day);
                grid.Children.Add(temps);

                card.Child = grid;
                ForecastPanel.Children.Add(card);
            }
        }

        private string DescribeWeather(int code)
        {
            if (code == 0) return "Ясно";
            if (code == 1) return "Преимущественно ясно";
            if (code == 2) return "Переменная облачность";
            if (code == 3) return "Пасмурно";
            if (code == 45 || code == 48) return "Туман";
            if (code >= 51 && code <= 57) return "Морось";
            if (code >= 61 && code <= 67) return "Дождь";
            if (code >= 71 && code <= 77) return "Снег";
            if (code >= 80 && code <= 82) return "Ливень";
            if (code >= 85 && code <= 86) return "Снегопад";
            if (code >= 95) return "Гроза";

            return "Неизвестно";
        }
    }
}
