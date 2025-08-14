using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IReceiptResourceRepository : IRepository<ReceiptResourceEntity>
    {
        Task AddAsync(int amount, Guid resourceId, Guid meauseId, Guid documentId, CancellationToken token);
        Task<List<ReceiptResourceEntity>> GetByResourceIdAsync(Guid resourceId, CancellationToken token);
        Task<List<ReceiptResourceEntity>> GetByDocumentIdAsync(Guid documentId, CancellationToken token);

    }
}
