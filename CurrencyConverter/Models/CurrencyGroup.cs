using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Models
{
    public class CurrencyGroup(string name, List<Currency> currencies) : List<Currency>(currencies)
    {
        public string Name { get; private set; } = name;
    }
}
