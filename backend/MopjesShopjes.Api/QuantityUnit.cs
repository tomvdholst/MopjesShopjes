using System.Text.Json.Serialization;

namespace MopjesShopjes.Api;

[JsonConverter(typeof(JsonStringEnumConverter<QuantityUnit>))] // Attribute to write enum as text in JSON
public enum QuantityUnit
{
    Pack,
    Kilogram,
    Gram,
    Liter,
    Milliliter,
}
