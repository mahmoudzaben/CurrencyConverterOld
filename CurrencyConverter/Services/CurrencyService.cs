using System.Diagnostics;
using System.Text.Json;


namespace CurrencyConverter.Services
{
    public class CurrencyService
    {
        private readonly string selectedCurrencyFilename = "SelectedCurrencyData.json";
        public CurrencyService() { }

        List<Currency>? currencyList;
        List<Currency>? selectedCurrencies;

        public async Task<List<Currency>> GetCurrencies()
        {
            if (currencyList?.Count > 0)
                return currencyList;

            using var stream = await FileSystem.OpenAppPackageFileAsync("CurrencyData.json");
            using var reader = new StreamReader(stream);
            var content = await reader.ReadToEndAsync();
            currencyList = JsonSerializer.Deserialize(content, CurrencyContext.Default.ListCurrency);

            currencyList ??= [];
            return currencyList;
        }

        public async Task<List<Currency>> GetSelectedCurrencies()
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
        public async Task<bool> SetSelectedCurrencies(List<Currency> value)
        {
            bool result = false;

            if (value?.Count > 1)
            {
                selectedCurrencies = value;
                string jsonFilename = Path.Combine(FileSystem.Current.AppDataDirectory, selectedCurrencyFilename);

                var content = JsonSerializer.Serialize(value, CurrencyContext.Default.ListCurrency);
                await File.WriteAllTextAsync(jsonFilename, content);
                currencyList = value;
                result = true;
            }

            return result;
        }
    }
}
