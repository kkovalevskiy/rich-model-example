namespace AnemicDomainModel.Model;

public interface ITransactionProvider
{
    Task<ITransaction> BeginTransaction(CancellationToken ct);
}