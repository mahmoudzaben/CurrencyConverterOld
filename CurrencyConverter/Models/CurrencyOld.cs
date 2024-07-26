using System.Diagnostics;
using System.Text.Json.Serialization;

namespace CurrencyConverter.Models
{
    //public class Currency : IEquatable<Currency>
    //{
    //    public required string Code { get; init; }
    //    public required string Description { get; init; }
    //    public required string Symbol { get; init; }
    //    public required string Image { get; init; }

    //    public bool Equals(Currency? other)
    //    {
    //        if (other == null) return false;

    //        if (ReferenceEquals(this, other)) return true;

    //        return this.Code == other.Code &&
    //            this.Description == other.Description &&
    //            this.Symbol == other.Symbol &&
    //            this.Image == other.Image;
    //    }

    //    public override bool Equals(object? obj) => this.Equals(obj as Currency);

    //    public override int GetHashCode() => (Code, Description, Symbol, Image).GetHashCode();

    //    public static bool operator ==(Currency? currency1, Currency? currency2)
    //    {
    //        if ((currency1 as object) == null || (currency2 as object) == null)
    //            return Object.Equals(currency1, currency2);

    //        return currency1.Equals(currency2);
    //    }

    //    public static bool operator !=(Currency? currency1, Currency? currency2)
    //    {
    //        if (currency1 as object == null || currency2 == null)
    //            return !Object.Equals(currency1, currency2);

    //        return !currency1.Equals(currency2);
    //    }
    //}

    //[JsonSerializable(typeof(List<Currency>))]
    //internal partial class CurrencyContext : JsonSerializerContext
    //{
    //}

}
