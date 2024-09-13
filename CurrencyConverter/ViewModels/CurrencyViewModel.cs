using CurrencyConverter.Services;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;

namespace CurrencyConverter.ViewModels
{
    public partial class CurrencyViewModel : BaseViewModel, IQueryAttributable
    {
        private bool isSelectionChanges = false;
        private readonly CurrencyService currencyService;
        private List<object> previousSelectedCurrencies = [];
        private List<Currency>? currencyCompleteList = [];
        public ObservableCollection<CurrencyGroup> Currencies { get; } = [];
        public ObservableCollection<object> SelectedCurrencies { get; } = [];

        [ObservableProperty]
        string searchText = String.Empty;

        [ObservableProperty]
        bool ignoreSelectedChanges = false;

        public CurrencyViewModel(CurrencyService currencyService)
        {
            Title = "Select currency";
            this.currencyService = currencyService;
            SelectedCurrencies.CollectionChanged += OnCollectionChanged;
            _ = GetCurrenciesAsync();
        }

        async Task GetCurrenciesAsync()
        {

            if (IsBusy) return;

            IsBusy = true;
            try
            {
                if (currencyCompleteList is null || currencyCompleteList.Count <= 0)
                {
                    currencyCompleteList = await currencyService.GetCurrenciesAsync();

                    // TODO: Something went wrong if we received null or empty list   
                    currencyCompleteList ??= [];
                }

                GetFilteredCurrencies(String.Empty);

                // use "GetSelectedCurrenciesAsync()" if you are only saving
                // selected currencies to the stored folder in the main page
                //await GetSelectedCurrenciesAsync();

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

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            IgnoreSelectedChanges = true;
            try
            {
                
                var qr = query["SelectedCurrencies"];
                if (qr is null)                     
                {
                    Debug.WriteLine("is null");
                    return; 
                }
                else
                {
                    Debug.WriteLine("is not null");
                    return;
                }

                if (query["SelectedCurrencies"] is ObservableCollection<Currency> selectedItems)
                {
                    SelectedCurrencies.Clear();
                    foreach (var item in selectedItems)
                    {
                        SelectedCurrencies.Add(item);
                    }

                    previousSelectedCurrencies = [.. SelectedCurrencies];
                }
            }
            finally
            {
                IgnoreSelectedChanges = false;
            }
        }

        // We don't need this function if we are passing selected items between pages.
        // it's only for the a tutorial to show the different ways to pass data. 
        async Task GetSelectedCurrenciesAsync()
        {
            var selectedCurrencies = await currencyService.GetSelectedCurrenciesAsync();
            SelectedCurrencies.Clear();

            foreach (var currency in selectedCurrencies)
            {
                SelectedCurrencies.Add(currency);
            }
        }

        private void GetFilteredCurrencies(string value)
        {
            if (currencyCompleteList is null || currencyCompleteList.Count <= 0)
                return;

            Currencies.Clear();
            var filteredCurrencies = currencyCompleteList;

            if (!String.IsNullOrEmpty(value))
            {
                filteredCurrencies = currencyCompleteList.Where(
                    x => x.Code.Contains(value, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(value, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var groupedDictionary = filteredCurrencies
                    .GroupBy(o => o.Code[..1])
                    .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var group in groupedDictionary)
            {
                Currencies.Add(new CurrencyGroup(group.Key, new(group.Value)));
            }
        }

        void SaveSelectedCurrencies(List<Currency> value)
        {
             _ = currencyService.SetSelectedCurrencies(value);
        }

        partial void OnSearchTextChanged(string value)
        {
            GetFilteredCurrencies(value);
        }

        void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {  
            if (IgnoreSelectedChanges) return;

            if (e.NewItems != null && e.NewItems.Count >= 2)            
            {
                 SaveSelectedCurrencies((List<Currency>)e.NewItems);
            }
            else if(e.OldItems != null )
            {
                List<object> selectedItems = (List<object>)e.OldItems;
                IgnoreSelectedChanges = true;
                try
                {
                    SelectedCurrencies.Clear();
                    foreach (var item in selectedItems)
                    {
                        SelectedCurrencies.Add(item);
                    }
                }
                finally
                {
                    IgnoreSelectedChanges = false;
                }
            }
        }

        [RelayCommand]
        private void Back()
        {
            Debug.WriteLine("Back button pressed");
        }

        [RelayCommand]
        private void SelectionChanged()
        {
            if (IgnoreSelectedChanges) return;

            IgnoreSelectedChanges = true;
            try
            {
                if (SelectedCurrencies.Count >= 2)
                {
                    List<Currency> saveList = [];
                    foreach (var obj in SelectedCurrencies) { saveList.Add((Currency)obj); }
                    previousSelectedCurrencies = [.. SelectedCurrencies];
                    SaveSelectedCurrencies(saveList);
                }
                else 
                {
                    IgnoreSelectedChanges = true;
                    try
                    {
                        SelectedCurrencies.Clear();
                        foreach (var item in previousSelectedCurrencies)
                        {
                            SelectedCurrencies.Add(item);
                        }
                    }
                    finally
                    {
                        IgnoreSelectedChanges = false;
                    }
                }                
            }
            finally
            {
                IgnoreSelectedChanges = false;
            }
           
        }
    }
}
