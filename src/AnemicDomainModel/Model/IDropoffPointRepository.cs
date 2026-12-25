namespace AnemicDomainModel.Model;

public interface IDropoffPointRepository
{
    Task<DropoffPoint?> FindById(long dropoffPointId, CancellationToken ct);
    
    Task Add(DropoffPoint dropoffPoint, CancellationToken ct);
    
    Task Update(DropoffPoint dropoffPoint, CancellationToken ct);
}