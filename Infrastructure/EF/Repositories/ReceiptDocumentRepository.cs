using Domain.DTO;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Linq;

namespace Infrastructure.EF.Repositories
{
    public class ReceiptDocumentRepository : IReceiptDocumentRepository
    {
        private readonly AppDbContext _context;

        public ReceiptDocumentRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task AddAsync(string number, DateOnly date, CancellationToken token)
        {
            if(string.IsNullOrWhiteSpace(number))
            {
                throw new ArgumentNullException(nameof(number));
            }
            if (date == DateOnly.MinValue || date == DateOnly.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(date));
            }
            var exists = await _context.ReceiptDocuments.AnyAsync(d=>d.Number.Equals(number),token);
            if (exists) 
            {
                throw new ReceiptDocumentException("Такой документ поступления уже существует!");
            }
            var document = new ReceiptDocumentEntity(number, date);
            await _context.ReceiptDocuments.AddAsync(document,token);
            await _context.SaveChangesAsync(token);
            

        }

        public async Task AddAsync(ReceiptDocumentEntity entity, CancellationToken token)
        {
            await AddAsync(entity.Number, entity.Date, token);
        }
        /// <summary>
        /// Метод создаёт документ вместе с ресурсами
        /// </summary>
        /// <param name="documentNumber"></param>
        /// <param name="documentDate"></param>
        /// <param name="resources"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task AddWithResourcesAsync(
            string documentNumber,
            DateOnly documentDate,
            List<(int Amount, Guid MeasureUnitId, Guid ResourceId)>? resources, 
            CancellationToken token)
        {

            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                if (string.IsNullOrWhiteSpace(documentNumber))
                    throw new ArgumentNullException("Номер документа не может быть пустым");


                var document = new ReceiptDocumentEntity(documentNumber, documentDate);
                await _context.ReceiptDocuments.AddAsync(document, token);

                if (resources?.Any() == true)
                {


                    var receiptResources = resources.Select(r => new ReceiptResourceEntity(
                        amount: r.Amount,
                        measureUnitId: r.MeasureUnitId,
                        resourceId: r.ResourceId,
                        documentId: document.Id
                    )).ToList();

                    document.ReceiptResources = receiptResources;
                    await _context.SaveChangesAsync(token);
                }
                else
                {
                    await _context.SaveChangesAsync(token);
                }
                await transaction.CommitAsync(token);
            }
            catch (Exception)
            {
                transaction.RollbackAsync(token);
                throw;
            }
        }
        
        public async Task<int> DeleteAsync(ReceiptDocumentEntity entity, CancellationToken token)
        {
            if (entity.Id == Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(entity.Id));
            }
            return await DeleteByIdAsync(entity.Id, token);
        }

        public async Task<int> DeleteByIdAsync(Guid id, CancellationToken token)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(id));
            }
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var res = await _context.ReceiptDocuments
                        .Where(d => d.Id == id)
                        .ExecuteDeleteAsync(token);

                await transaction.CommitAsync(token);
                return res;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<List<ReceiptDocumentEntity>> GetAllAsync(CancellationToken token)
        {
            return await _context.ReceiptDocuments
                .AsNoTracking()
                .Include(d=>d.ReceiptResources)
                    .ThenInclude(r=>r.MeasureUnit)
                .OrderByDescending(d => d.Date)
                .ToListAsync(token);
        }

        public async Task<List<ReceiptDocumentEntity>> GetByDateAsync(DateOnly date, CancellationToken token)
        {
            if (date == DateOnly.MinValue || date == DateOnly.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(date));
            }
            return await _context.ReceiptDocuments
                .AsNoTracking()
                .Where(d=>d.Date.Equals(date))
                .ToListAsync(token);
        }

        public async Task<ReceiptDocumentEntity> GetByIdAsync(Guid id, CancellationToken token)
        {
            var document = await _context.ReceiptDocuments
                .Include(d => d.ReceiptResources)
                    .ThenInclude(r => r.Resource)
                .Include(d => d.ReceiptResources)
                    .ThenInclude(r => r.MeasureUnit)
                .AsSplitQuery()
                .FirstOrDefaultAsync(d => d.Id == id, token);

            return document ?? throw new ReceiptDocumentException("Документ не найден");
        }

        public async Task<int> UpdateAsync(ReceiptDocumentEntity entity, CancellationToken token)
        {
            if(entity.Date==DateOnly.MinValue ||  entity.Date==DateOnly.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(entity.Date));
            }
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
               var res = await _context.ReceiptDocuments
                    .Where(d => d.Id == entity.Id)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(d => d.Date, entity.Date), token);
                await transaction.CommitAsync(token);
                return res;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }

        public async Task<ReceiptDocumentEntity> GetByNumberAsync(string number, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(number))
            { 
                throw new ArgumentNullException(nameof(number));
            }
            return await _context.ReceiptDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(d=>d.Number.Equals(number),token)
                ?? throw new ReceiptDocumentException("Документа с таким номером не существует");
        }
        public async Task<bool> IsExistsByNumber(string number, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                throw new ArgumentNullException(nameof(number));
            }
            return await _context.ReceiptDocuments
                .AsNoTracking()
                .AnyAsync(d => d.Number.Equals(number), token);
        }

        public async Task EditWithResourcesAsync(ReceiptDocumentEditDto documentDto, CancellationToken token)
        {
            if(documentDto.Id==Guid.Empty)
            {
                throw new ArgumentException("Не может быть пустым", nameof(documentDto.Id));
            }
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                await _context.ReceiptDocuments
                    .Where(d=>d.Id==documentDto.Id)
                    .ExecuteUpdateAsync(s=>
                    s.SetProperty(d=>d.Number, documentDto.Number)
                    .SetProperty(d=>d.Date,documentDto.Date), token);

                var resourcesIds = await _context.ReceiptResources
                    .Where(r => r.DocumentId == documentDto.Id)
                    .Select(r => r.Id)
                    .ToListAsync(token);
                var newResources = documentDto.Resources
                    .Where(r=>r.Amount>=0)
                    .Select(r=>( Id:r.Id, Amount:r.Amount))
                    .ToList();

                List<Guid> newResourcesIds = newResources.Select(r => (Guid)r.Id).ToList();
                var resourcesDictionary = newResources.ToDictionary(r => r.Id, r => r.Amount);
                var idsToDelete = resourcesIds.Except(newResourcesIds);

                await _context.ReceiptResources
                    .Where(r => idsToDelete.Contains(r.Id))
                    .ExecuteDeleteAsync(token);

                foreach (var resource in newResources)
                {
                    if (resource.Amount >= 0)
                    {
                        await _context.ReceiptResources
                            .Where(r=>r.Id==resource.Id)
                            .ExecuteUpdateAsync(s =>
                                s.SetProperty(r => r.Amount, resource.Amount), token);
                    }
                }
                await transaction.CommitAsync(token);
                await _context.SaveChangesAsync();
            }
            catch(Exception)
            {
                await transaction.RollbackAsync(token);
                throw;
            }
        }
        public async Task<List<ReceiptDocumentEntity>> FilterDocumentsAsync(
            List<Guid>? documentIds,
            List<Guid>? resourceIds,
            List<Guid>? measureUnitIds,
            DateOnly? startDate,
            DateOnly? endDate,
            CancellationToken token)
        {
            var query = _context.ReceiptDocuments
                .Include(d => d.ReceiptResources)
                    .ThenInclude(r => r.Resource)
                .Include(d => d.ReceiptResources)
                    .ThenInclude(r => r.MeasureUnit)
                .AsQueryable();

            if (documentIds != null && documentIds.Any())
            {
                query = query.Where(d => documentIds.Contains(d.Id));
            }

            if ((resourceIds != null && resourceIds.Any()) ||
                (measureUnitIds != null && measureUnitIds.Any()))
            {
                query = query.Where(d => d.ReceiptResources.Any(r =>
                    (resourceIds == null || !resourceIds.Any() || resourceIds.Contains(r.ResourceId)) &&
                    (measureUnitIds == null || !measureUnitIds.Any() || measureUnitIds.Contains(r.MeasureUnitId))
                ));
            }
            if (startDate != default && endDate != default)
            {
                query = query.Where(d => d.Date >= startDate && d.Date <= endDate);
            }
            else if (startDate != default)
            {
                query = query.Where(d => d.Date >= startDate);
            }
            else if (endDate != default)
            {
                query = query.Where(d => d.Date <= endDate);
            }
            return await query.OrderBy(d=>d.Date).ToListAsync(token);
        }
    }
}
