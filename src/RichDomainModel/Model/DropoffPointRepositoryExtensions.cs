using RichDomainModel.ValueObjects;

namespace RichDomainModel.Model;

public static class DropoffPointRepositoryExtensions
{
    public static async Task<DropoffPoint> GetById(
        this IDropoffPointRepository repository, 
        DropoffPointId dropoffPointId)
        => await repository.FindById(dropoffPointId) ?? throw new DomainException(
            $"Can not find dropoff point with id {dropoffPointId}");
}