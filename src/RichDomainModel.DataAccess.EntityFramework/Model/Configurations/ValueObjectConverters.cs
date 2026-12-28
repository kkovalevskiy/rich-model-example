using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.DataAccess.EntityFramework.Model.Configurations;

internal static class ValueObjectConverters
{
    public static readonly ValueConverter<SellerWarehouseId, long> SellerWarehouseIdConverter =
        new(id => id.Value, value => SellerWarehouseId.From(value));

    public static readonly ValueConverter<DropoffPointId, long> DropoffPointIdConverter =
        new(id => id.Value, value => DropoffPointId.From(value));

    public static readonly ValueConverter<DropoffPointId?, long?> NullableDropoffPointIdConverter =
        new(
            id => id.HasValue ? id.Value.Value : (long?)null,
            value => value.HasValue ? DropoffPointId.From(value.Value) : (DropoffPointId?)null);

    public static readonly ValueConverter<Count, int> CountConverter =
        new(count => count.Value, value => Count.From(value));
}
