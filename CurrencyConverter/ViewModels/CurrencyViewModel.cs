using CurrencyConverter.Services;
using System.Collections.ObjectModel;

namespace CurrencyConverter.ViewModels
{
    public partial class CurrencyViewModel : BaseViewModel
    {
        private readonly CurrencyService currencyService;
        private List<Currency>? currenciesList = [];
        public ObservableCollection<CurrencyGroup> Currencies { get; } = [];
        public ObservableCollection<object> SelectedCurrencies { get; } = [];

        [ObservableProperty]
        string searchText = String.Empty;

        public CurrencyViewModel(CurrencyService currencyService)
        {
            Title = "Select currency";
            this.currencyService = currencyService;
            _ = GetCurrenciesAsync();
        }

        async Task GetCurrenciesAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            try
            {
                if (currenciesList is null || currenciesList.Count <= 0)
                {
                    currenciesList = await currencyService.GetCurrencies();
                    currenciesList ??= [];
                }

                GetFilteredCurrencies(String.Empty);
                await GetSelectedCurrencies();

                // grouping using c# sql statement.
                //var groupedByFirstLetter =
                //    from currency in currenciesList
                //    let firstLetter = currency.Code[. .1]
                //    group currency by firstLetter into currencyGroup
                //    orderby currencyGroup.Key
                //    select currencyGroup;

                //Currencies.Clear();

                //foreach (var currencyGroup in groupedByFirstLetter)
                //{
                //    List<Currency> currencyList = [];
                //    foreach (var currency in currencyGroup)
                //    {
                //        currencyList.Add(currency);
                //    }
                //    Currencies.Add(new CurrencyGroup(currencyGroup.Key, new List<Currency>(currencyList)));
                //}

                // without grouping
                //foreach (var currency in currencies)
                //{
                //    Currencies.Add(currency);
                //}
            }
            finally
            {
                IsBusy = false;
            }

        }

        async Task GetSelectedCurrencies()
        {
            var selectedCurrencies = await currencyService.GetSelectedCurrencies();
            SelectedCurrencies.Clear();

            foreach (var currency in selectedCurrencies)
            {
                SelectedCurrencies.Add(currency);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            GetFilteredCurrencies(value);
        }


        private void GetFilteredCurrencies(string value)
        {
            if (currenciesList is null || currenciesList.Count <= 0)
                return;

            Currencies.Clear();
            var filteredList = currenciesList;

            if (!String.IsNullOrEmpty(value))
            {
                filteredList = currenciesList.Where(
                    x => x.Code.Contains(value, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(value, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var groupedDictionary = filteredList
                    .GroupBy(o => o.Code[..1])
                    .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var group in groupedDictionary)
            {
                Currencies.Add(new CurrencyGroup(group.Key, new(group.Value)));
            }
        }

        [RelayCommand]
        private async Task SelectionChanged()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                List<Currency> saveList = [];
                foreach (var obj in SelectedCurrencies) { saveList.Add((Currency)obj); }

                bool isSaved = await currencyService.SetSelectedCurrencies(saveList);
                if (!isSaved)
                {
                    var selectedList = await currencyService.GetSelectedCurrencies();
                    if (selectedList != null)
                    {
                        SelectedCurrencies.Clear();
                        foreach (var currency in selectedList) { SelectedCurrencies.Add(currency); }
                    }
                }
            }
            finally
            {
                IsBusy = false;
            }
           
        }
    }
}
