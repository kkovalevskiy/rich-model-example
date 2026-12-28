using AnemicDomainModel.Model;
using Microsoft.EntityFrameworkCore.Storage;

namespace AnemicDomainModel.DataAccess.EntityFramework.Transactions;

public class EntityFrameworkTransaction(IDbContextTransaction transaction) : ITransaction
{
    public Task Commit() => transaction.CommitAsync();

    public ValueTask DisposeAsync() => transaction.DisposeAsync();
}
