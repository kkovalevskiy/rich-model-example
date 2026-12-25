namespace AnemicDomainModel.Model;

public interface ITransaction: IAsyncDisposable
{
    Task Commit(CancellationToken ct);
}