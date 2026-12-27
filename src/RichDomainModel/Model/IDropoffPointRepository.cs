using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public interface IDropoffPointRepository
{
    Task<DropoffPoint?> FindById(DropoffPointId dropoffPointId);
    
    Task Add(DropoffPoint dropoffPoint);
    
    Task Update(DropoffPoint dropoffPoint);
}