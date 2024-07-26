using CurrencyConverter.Services;
using CurrencyConverter.Views;
using System.Collections.ObjectModel;

namespace CurrencyConverter.ViewModels
{
    public partial class ConvertViewModel : BaseViewModel
    {
        
        public ObservableCollection<Currency> Currencies { get; } = [];

        [ObservableProperty]
        Currency? selectedCurrency;

        readonly CurrencyService currencyService;
        public ConvertViewModel(CurrencyService currencyService)
        {
            Title = "Convert";
            this.currencyService = currencyService;
            _ = GetSelectedCurrenciesAsync();

        }
                        
        //public Currency? SelectedCurrency 
        //{ 
        //    get { return selectedCurrency; } 
        //    set 
        //    { 
        //        selectedCurrency = value;
        //        NotifyPropertyChanged();
        //    } 
        //}

        async Task GetSelectedCurrenciesAsync()
        {
            if (IsBusy)
                return;

            if (Currencies.Count != 0) 
                Currencies.Clear();

            var selectedCurrencies = await currencyService.GetSelectedCurrencies();

            foreach (var currency in selectedCurrencies)
            {
                Currencies.Add(currency);
            }

            if (Currencies.Count != 0)
                SelectedCurrency = Currencies.First();

        }

        [RelayCommand]
        async Task GoToCurrencies()
        {
            await Shell.Current.GoToAsync(nameof(CurrencyPage));
        }
    }
}
