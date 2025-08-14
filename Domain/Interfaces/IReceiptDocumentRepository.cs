using Domain.DTO;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IReceiptDocumentRepository : IRepository<ReceiptDocumentEntity>
    {
        Task AddAsync(string number, DateOnly date,CancellationToken token);
        Task<List<ReceiptDocumentEntity>> GetByDateAsync(DateOnly date, CancellationToken token);
        Task<ReceiptDocumentEntity> GetByNumberAsync(string number, CancellationToken token);
        Task<bool> IsExistsByNumber(string number, CancellationToken token);
        Task AddWithResourcesAsync(
            string documentNumber,
            DateOnly documentDate,
            List<(int Amount, Guid MeasureUnitId, Guid ResourceId)>? resources,
            CancellationToken token);
       
        Task EditWithResourcesAsync(ReceiptDocumentEditDto documentDto, CancellationToken token);
        Task<List<ReceiptDocumentEntity>> FilterDocumentsAsync(
            List<Guid>? documentIds,
            List<Guid>? resourceIds,
            List<Guid>? measureUnitIds,
            DateOnly? startDate,
            DateOnly? endDate,
            CancellationToken token);
    }
}
