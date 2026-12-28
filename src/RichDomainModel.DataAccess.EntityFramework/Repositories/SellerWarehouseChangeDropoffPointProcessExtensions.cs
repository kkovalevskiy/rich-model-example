using Microsoft.EntityFrameworkCore.ChangeTracking;
using RichDomainModel.DataAccess.EntityFramework.Model.Configurations;
using RichDomainModel.Model;
using RichDomainModel.ValueObjects;

namespace RichDomainModel.DataAccess.EntityFramework.Repositories;

internal static class SellerWarehouseChangeDropoffPointProcessExtensions
{
    public static ChangeDropoffPointProcessData? GetChangeDropoffPointProcessData(
        this EntityEntry<SellerWarehouseData> entry)
    {
        var newDropoffPointId = entry
            .Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeNewDropoffPointId)
            .CurrentValue;

        if (newDropoffPointId is null)
        {
            return null;
        }

        return new ChangeDropoffPointProcessData
        {
            SellerWarehouseId = entry.Entity.SellerWarehouseId,
            NewDropoffPointId = newDropoffPointId.Value,
            OldDropoffPointId = entry
                .Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeOldDropoffPointId)
                .CurrentValue
        };
    }

    public static void SetChangeDropoffPointProcessData(
        this EntityEntry<SellerWarehouseData> entry,
        ChangeDropoffPointProcessData? processData)
    {
        entry.Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeNewDropoffPointId).CurrentValue =
            processData?.NewDropoffPointId;

        entry.Property<DropoffPointId?>(SellerWarehouseShadowProperties.ChangeOldDropoffPointId).CurrentValue =
            processData?.OldDropoffPointId;
    }
}
