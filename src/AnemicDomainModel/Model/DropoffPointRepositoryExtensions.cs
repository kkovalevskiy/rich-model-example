namespace AnemicDomainModel.Model;

public static class DropoffPointRepositoryExtensions
{
    public static async Task<DropoffPoint> GetById(
        this IDropoffPointRepository repository, 
        long dropoffPointId, 
        CancellationToken ct)
        => await repository.FindById(dropoffPointId, ct) ?? throw new DomainException(
            $"Can not find dropoff point with id {dropoffPointId}");
}