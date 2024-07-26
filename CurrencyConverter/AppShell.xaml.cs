using CurrencyConverter.Views;

namespace CurrencyConverter
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(CurrencyPage), typeof(CurrencyPage));
        }
    }
}
