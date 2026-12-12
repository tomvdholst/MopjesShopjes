using System.Text.Json.Serialization;

namespace MopjesShopjes.Api;

[JsonConverter(typeof(JsonStringEnumConverter<QuantityUnit>))] // Read and write QuantityUnit as text in JSON (e.g. "Liter"), instead of a number
public enum QuantityUnit
{
    Piece,
    Kilogram,
    Gram,
    Liter,
    Milliliter,
}
