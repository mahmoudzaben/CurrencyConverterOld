using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CurrencyConverter.Models
{
    public record Currency
    {     
        public required string Code { get; init; }
        public required string Description { get; init; }
        public required string Symbol { get; init; }
        public required string Image { get; init; }
    }

    [JsonSerializable(typeof(List<Currency>))]
    internal partial class CurrencyContext : JsonSerializerContext
    {
    }
}
