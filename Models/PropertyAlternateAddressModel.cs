namespace WebPresDB.Models;

/// <summary>
/// An editable alternate address for a property, as shown in the Alternate Addresses grid on the
/// property details page. Mirrors the shape of <see cref="PropertyAlternateAddress"/> but uses a
/// <see cref="City"/> list of valid values for the city drop-down rather than a city ID, because the
/// PresDB schema stores the city name on the address row itself.
/// </summary>
public sealed class PropertyAlternateAddressModel
{
    public int PropertyAlternateAddressId { get; set; }
    public int PropertyId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string Street2 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Zip4 { get; set; } = string.Empty;
    public DateTime? RecAddDate { get; set; }
    public string? RecAddBy { get; set; }
    public DateTime? RecModDate { get; set; }
    public string? RecModBy { get; set; }
}
