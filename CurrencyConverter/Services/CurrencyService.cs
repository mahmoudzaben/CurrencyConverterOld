using System.Diagnostics;
using System.Text.Json;


namespace CurrencyConverter.Services
{
    public class CurrencyService
    {
        private readonly string selectedCurrencyFilename = "SelectedCurrencyData.json";
        public CurrencyService() { }

        List<Currency>? currencies;
        List<Currency>? selectedCurrencies;

        public async Task<List<Currency>> GetCurrenciesAsync()
        {
            if (currencies?.Count > 0)
                return currencies;

            using var stream = await FileSystem.OpenAppPackageFileAsync("CurrencyData.json");
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();
            currencies = JsonSerializer.Deserialize(content, CurrencyContext.Default.ListCurrency);

            // if it's null or empty then there is something went wrong
            currencies ??= [];
            return currencies;
        }

        public async Task<List<Currency>> GetSelectedCurrenciesAsync()
        {
            if (selectedCurrencies?.Count > 1)
            {
                return selectedCurrencies;
            }

            string jsonFilename = Path.Combine(FileSystem.Current.AppDataDirectory, selectedCurrencyFilename);
            if (File.Exists(jsonFilename))
            {
                var content = await File.ReadAllTextAsync(jsonFilename);
                selectedCurrencies = JsonSerializer.Deserialize(content, CurrencyContext.Default.ListCurrency);
            }

            selectedCurrencies ??= [];
            //  TODO: check if selected currencies equals to 1 then there is something wrong.

            // reset selected currencies.
            // TODO: it should be set by the user UI
            if (selectedCurrencies.Count <= 0)
            {
                selectedCurrencies =
                [
                    // hardcoded list
                    new Currency()
                    {
                        Code = "USD",
                        Description = "United States Dollar",
                        Symbol = "$",
                        Image = "us.svg"
                    },
                    new Currency()
                    {
                        Code = "EUR",
                        Description = "Euro",
                        Symbol = "€",
                        Image = "eu.svg"
                    },
                ];

                await SetSelectedCurrencies(selectedCurrencies);
            }

            return selectedCurrencies;
        }
        public async Task SetSelectedCurrencies(List<Currency> value)
        {
            selectedCurrencies = value;
            string jsonFilename = Path.Combine(FileSystem.Current.AppDataDirectory, selectedCurrencyFilename);
            
            var content = JsonSerializer.Serialize(value, CurrencyContext.Default.ListCurrency);
            await File.WriteAllTextAsync(jsonFilename, content);                
           
        }
    }
}
