using WebPresDB.Models;

namespace WebPresDB.Services;

public interface IPropertyService
{
    Task<PropertySearchPage> SearchPropertiesAsync(
        string searchTerm,
        string city,
        string propertyId,
        IReadOnlyCollection<string> hudProgramTypeGroupCodes,
        int offset,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<PropertyDetailsModel?> GetPropertyDetailsAsync(int propertyId, CancellationToken cancellationToken = default);

    Task SaveCommentAsync(int propertyId, string comment, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the alternate addresses for a property, ordered by street address.
    /// </summary>
    Task<IReadOnlyList<PropertyAlternateAddressModel>> GetAlternateAddressesAsync(
        int propertyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns how many alternate addresses a property has. Used by the property page to set the
    /// Alternate Addresses tab indicator without the grid having to be rendered first.
    /// </summary>
    Task<int> GetAlternateAddressCountAsync(
        int propertyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts a new alternate address for <see cref="PropertyAlternateAddressModel.PropertyId"/> and
    /// returns the saved row (with its new ID). Refuses to overwrite an existing address.
    /// </summary>
    Task<PropertyAlternateAddressModel> AddAlternateAddressAsync(
        PropertyAlternateAddressModel address,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one existing alternate address, matched on
    /// <see cref="PropertyAlternateAddressModel.PropertyAlternateAddressId"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The address no longer exists.</exception>
    Task UpdateAlternateAddressAsync(
        PropertyAlternateAddressModel address,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently deletes one alternate address.
    /// </summary>
    /// <exception cref="InvalidOperationException">The address no longer exists.</exception>
    Task DeleteAlternateAddressAsync(
        int propertyAlternateAddressId,
        int propertyId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the city/town names offered by the city drop-down on an address form.
    /// </summary>
    Task<IReadOnlyList<string>> GetCityNamesAsync(CancellationToken cancellationToken = default);
}

public sealed record PropertySearchPage(IReadOnlyList<PropertyModel> Items, int TotalCount);