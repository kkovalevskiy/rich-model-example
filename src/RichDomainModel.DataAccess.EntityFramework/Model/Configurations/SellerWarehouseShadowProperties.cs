namespace RichDomainModel.DataAccess.EntityFramework.Model.Configurations;

// ChangeDropoffPointProcessData is a part of the SellerWarehouse aggregate state, but
// SellerWarehouseData has no members for it, so the process columns are mapped as shadow
// properties of the seller_warehouses row.
internal static class SellerWarehouseShadowProperties
{
    public const string ChangeNewDropoffPointId = "ChangeNewDropoffPointId";

    public const string ChangeOldDropoffPointId = "ChangeOldDropoffPointId";
}
