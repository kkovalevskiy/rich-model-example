using AnemicDomainModel.Model;

namespace AnemicDomainModel.DataAccess.EntityFramework.Transactions;

public class EntityFrameworkTransactionProvider(AnemicDomainModelDbContext dbContext) : ITransactionProvider
{
    public async Task<ITransaction> BeginTransaction() =>
        new EntityFrameworkTransaction(await dbContext.Database.BeginTransactionAsync());
}
