using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF.Repositories
{
    public class ReceiptResourceRepository : IReceiptResourceRepository
    {

        private readonly AppDbContext _context;

        public ReceiptResourceRepository(AppDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// Метод добавляет новый ресурс поступления.
        /// </summary>
        /// <param name="amount">Количество ресурсов</param>
        /// <param name="resourceId">Идентификатор ресурса, с которым связан ресурс поступления</param>
        /// <param name="measureId">Идентификатор единицы измерения</param>
        /// <param name="documentId">Идентификатор документа поступления</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task AddAsync(int amount, Guid resourceId, Guid measureId, Guid documentId, CancellationToken token)
        {
            if(amount <0)
            {
                throw new ArgumentException("Не может быть отрицательным",nameof(amount));
            }
            if(measureId == Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(measureId));
            }
            if (resourceId == Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(resourceId));
            }
            if (documentId == Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(documentId));
            }
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var allExist = await _context.Resources
                    .Where(r => r.Id == resourceId)
                    .Select(r => new
                    {
                        HasResource = true,
                        HasMeasure = _context.MeasureUnits.Any(m => m.Id == measureId),
                        HasDocument = _context.ReceiptDocuments.Any(d => d.Id == documentId)
                    })
                    .FirstOrDefaultAsync(token);

                if (allExist == null || !allExist.HasMeasure || !allExist.HasDocument)
                {
                    throw new InvalidOperationException("Одна или несколько сущностей не найдены");
                }
                var resource = new ReceiptResourceEntity(amount, measureId, resourceId, documentId);
                await _context.ReceiptResources.AddAsync(resource, token);
                await _context.SaveChangesAsync(token);
                await transaction.CommitAsync(token);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }
        /// <summary>
        /// Метод создаёт новый ресурс поступления.
        /// </summary>
        /// <param name="entity">Объект ресурса поступления</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task AddAsync(ReceiptResourceEntity entity, CancellationToken token)
        {
            await AddAsync(entity.Amount,entity.ResourceId,entity.MeasureUnitId,entity.DocumentId,token);
        }

        /// <summary>
        /// Метод удаляет ресурс поступления, если таковой существует в БД.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<int> DeleteAsync(ReceiptResourceEntity entity, CancellationToken token)
        {
            if(entity.Id==Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(entity.Id));
            }
            return await DeleteByIdAsync(entity.Id, token);
        }
        /// <summary>
        /// Удаляет ресурс поступления по его идентификатору, если таковой существует в БД.
        /// </summary>
        /// <param name="id">Идентификатор ресурса поступления</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> DeleteByIdAsync(Guid id, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var res= await _context.ReceiptDocuments
                               .Where(rr => rr.Id == id)
                               .ExecuteDeleteAsync(token);
                await transaction.CommitAsync(token);
                return res;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }
        /// <summary>
        /// Метод возвращает всю коллекцию ресурсов поступления
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<ReceiptResourceEntity>> GetAllAsync(CancellationToken token)
        {
            return await _context.ReceiptResources
                .AsNoTracking()
                .ToListAsync(token);
        }
        /// <summary>
        /// Метод возвращает список ресурсов поступления, связанных с определённым документом поступления
        /// </summary>
        /// <param name="documentId">Идентификатор документа поступления</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<ReceiptResourceEntity>> GetByDocumentIdAsync(Guid documentId, CancellationToken token)
        {
            return await _context.ReceiptResources
                .AsNoTracking()
                .Where(rr=>rr.DocumentId==documentId)
                .ToListAsync(token);
        }
        /// <summary>
        /// Метод возвращает объект ресурса поступления по указанному идентификатору
        /// </summary>
        /// <param name="id">Идентификатор ресурса поступления</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ReceiptResourceException"></exception>
        public async Task<ReceiptResourceEntity> GetByIdAsync(Guid id, CancellationToken token)
        {
            return await _context.ReceiptResources
                .AsNoTracking()
                .FirstOrDefaultAsync(rr => rr.Id == id, token) 
                ?? throw new ReceiptResourceException("Такого ресурса поступления не существует!");
        }
        /// <summary>
        /// Метод возвращает коллекцию ресурсов поступления, связанных с указанным ресурсом
        /// </summary>
        /// <param name="resourceId">Идентификатор ресурса</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<ReceiptResourceEntity>> GetByResourceIdAsync(Guid resourceId, CancellationToken token)
        {
            return await _context.ReceiptResources
                .AsNoTracking()
                .Where(rr=>rr.ResourceId==resourceId)
                .ToListAsync(token);
        }
        /// <summary>
        /// Метод обновляет ресурс поступления по переданному в метод объекту
        /// </summary>
        /// <param name="entity">Объект ресурса поступления, данные из которого обновят хранящиеся в БД.</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(ReceiptResourceEntity entity, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var res= await _context.ReceiptResources
                    .Where(rr => rr.Id == entity.Id)
                    .ExecuteUpdateAsync(s =>
                    s.SetProperty(rr => rr.Amount, entity.Amount)
                    .SetProperty(rr => rr.MeasureUnitId, entity.MeasureUnitId)
                    .SetProperty(rr => rr.ResourceId, entity.ResourceId)
                    .SetProperty(rr => rr.DocumentId, entity.DocumentId), token);
                await transaction.CommitAsync(token);
                return res;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }
    }
}
