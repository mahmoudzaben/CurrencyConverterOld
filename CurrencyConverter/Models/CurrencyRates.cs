using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static Microsoft.Maui.Controls.Internals.Profile;

namespace CurrencyConverter.Models
{
    public class CurrencyRates
    {
        public MetaInfo? Meta { get; set; }
        public Dictionary<string, Rate>? Data { get; set; }
    }

    public class MetaInfo
    {
        [JsonPropertyName("last_updated_at")]
        public DateTimeOffset LastUpdatedAt { get; set; }
    }
}
