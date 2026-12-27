namespace AnemicDomainModel.Model;

public static class DropoffPointRepositoryExtensions
{
    public static async Task<DropoffPoint> GetById(
        this IDropoffPointRepository repository, 
        long dropoffPointId)
        => await repository.FindById(dropoffPointId) ?? throw new DomainException(
            $"Can not find dropoff point with id {dropoffPointId}");
}