using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace Ozon
{
    public sealed partial class MainPage : Page
    {
        private readonly Uri ozonUri =
            new Uri("https://www.ozon.ru/");

        public MainPage()
        {
            this.InitializeComponent();
            OzonBrowser.Navigate(ozonUri);
        }

        private void Back_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (OzonBrowser.CanGoBack)
                OzonBrowser.GoBack();
        }

        private void Reload_Click(
            object sender,
            RoutedEventArgs e)
        {
            OzonBrowser.Refresh();
        }

        private void OzonBrowser_NavigationStarting(
            WebView sender,
            WebViewNavigationStartingEventArgs args)
        {
            LoadingRing.IsActive = true;
            LoadingRing.Visibility = Visibility.Visible;
        }

        private void OzonBrowser_NavigationCompleted(
            WebView sender,
            WebViewNavigationCompletedEventArgs args)
        {
            LoadingRing.IsActive = false;
            LoadingRing.Visibility = Visibility.Collapsed;

            if (!args.IsSuccess)
            {
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Ошибка загрузки",
                    Content = "Не удалось открыть Ozon. Проверь подключение к интернету.",
                    CloseButtonText = "OK"
                };

                dialog.ShowAsync();
            }
        }
    }
}
