namespace AnemicDomainModel.Model;

public interface IDropoffPointRepository
{
    Task<DropoffPoint?> FindById(long dropoffPointId);
    
    Task Add(DropoffPoint dropoffPoint);
    
    Task Update(DropoffPoint dropoffPoint);
}