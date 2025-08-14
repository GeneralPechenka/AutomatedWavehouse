using Domain.DTO;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF.Repositories
{
    public class ResourceRepository : IResourceRepository
    {

        private readonly AppDbContext _context;

        public ResourceRepository(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Метод создаёт новый ресурс, если такового нет в БД.
        /// </summary>
        /// <param name="name">Название ресурса</param>
        /// <param name="measureId">Связаная с ресурсом единица измерения</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ResourceException"></exception>
        public async Task AddAsync(string name, Guid measureId, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Название должно быть указано", nameof(name));
            }
            if (measureId == Guid.Empty)
            {
                throw new ArgumentNullException("Должен быть указан", nameof(measureId));
            }

            var resource = new ResourceEntity(name, StateEnum.Active, measureId);
            await AddAsync(resource, token);
        }

        /// <summary>
        /// Метод создаёт новый ресурс, если такового нет в БД.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ResourceException"></exception>
        public async Task AddAsync(ResourceEntity entity, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(entity.Name)) throw new ArgumentNullException("name");
            if (entity.State == StateEnum.Archive)
            {
                throw new ResourceException("Нельзя создать новый ресурс в состоянии \"В архиве\" ");
            }
            if (entity.MeasureUnitId == Guid.Empty)
            {
                throw new ArgumentNullException("Должен быть указан", nameof(entity.MeasureUnitId));
            }
            var exists = await IsExistAsync(entity.Id, entity.Name, token);
            if (exists)
            {
                throw new ResourceException("Такой ресурс уже существует");
            }

            await _context.Resources.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Метод изменяет состояние ресурса, если оно отличается.
        /// </summary>
        /// <param name="entity">Ресурс</param>
        /// <param name="state">Состояние, на которое нужно поменять</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task ChangeStateAsync(Guid id, StateEnum state, CancellationToken token)
        {
            await _context.Resources.Where(r => r.Id == id && r.State != state)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(r => r.State, state), token);
        }

        /// <summary>
        /// Метод удаляет ресурс из БД.
        /// </summary>
        /// <param name="entity">Ресурс, который нужно удалить</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> DeleteAsync(ResourceEntity entity, CancellationToken token)
        {
            return await DeleteByIdAsync(entity.Id, token);
        }

        /// <summary>
        /// Метод удаляет ресурс из БД по переданному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> DeleteByIdAsync(Guid id, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var res = await _context.Resources.Where(r => r.Id == id).ExecuteDeleteAsync(token);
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
        /// Возвращает коллекцию всех ресурсов, находящихся в БД
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<ResourceEntity>> GetAllAsync(CancellationToken token)
        {
            return await _context.Resources
                .Include(r => r.MeasureUnit)
                .AsNoTracking()
                .OrderBy(r=>r.Name)
                .ThenBy(r=>r.MeasureUnit.Name)
                .ToListAsync(token);
        }

        /// <summary>
        /// Метод находит ресурс по переданному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="token"></param>
        /// <returns>Объект ресурса</returns>
        /// <exception cref="ResourceException"></exception>
        public async Task<ResourceEntity> GetByIdAsync(Guid id, CancellationToken token)
        {
            return await _context.Resources
                .Include(r => r.MeasureUnit)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id, token)
                ?? throw new ResourceException("Такого ресурса не существует!");
        }

        public async Task<(Guid Id, string Name, StateEnum State, string UnitName, int Amount)>
            GetByIdWithAmountAsync(Guid id, CancellationToken token)
        {
            var resource = await _context.Resources
                .AsNoTracking()
                .Include(r => r.MeasureUnit)
                .Include(r => r.ReceiptResources)
                .FirstOrDefaultAsync(r => r.Id == id, token)
                ?? throw new ResourceException("Такого ресурса не существует!");

            return (
                Id: resource.Id,
                Name: resource.Name,
                State: resource.State,
                UnitName: resource.MeasureUnit.Name,
                Amount: resource.ReceiptResources.Sum(rr => rr.Amount)
            );
        }

        /// <summary>
        /// Возвращает отфильтрованную по состоянию коллекцию ресурсов
        /// </summary>
        /// <param name="state"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<ResourceEntity>> GetByStateAsync(StateEnum state, CancellationToken token)
        {
            return await _context.Resources
                .Include(r => r.MeasureUnit)
                .AsNoTracking()
                .Where(r => r.State == state)
                .OrderBy(r=>r.Name)
                .ThenBy(r=>r.MeasureUnit.Name)
                .ToListAsync(token);
        }
        /// <summary>
        /// Метод обновляет экземпляр ресурса, кроме его состояния и идентификатора
        /// </summary>
        /// <param name="entity">Экземпляр ресурса</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(ResourceEntity entity, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                int res =  await _context.Resources
                    .Where(r => r.Id == entity.Id)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(r => r.Name, entity.Name)
                         .SetProperty(r => r.MeasureUnitId, entity.MeasureUnitId),
                    token);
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
        /// Метод проверяет, содержится ли в БД кортеж с таким ресурсом.
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="name">Название ресурса</param>
        /// <param name="token"></param>
        /// <returns>true - если ресурс существует, false - если ресурса не существут. </returns>
        private async Task<bool> IsExistAsync(Guid id, string name, CancellationToken token)
        {
            return await _context.Resources.AnyAsync(r => r.Id == id || r.Name == name, token);
        }
        /// <summary>
        /// Метод определяет, можно удалить ресурс или нет.
        /// </summary>
        /// <param name="id">Идентификатор ресурса</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ResourceException"></exception>
        public async Task<bool> CanDeleteAsync(Guid id, CancellationToken token)
        {
            var resource = await _context.Resources
                .AsNoTracking()
                .Include(r => r.ReceiptResources)
                .FirstOrDefaultAsync(r => r.Id == id, token)
                ?? throw new ResourceException("Такого ресурса не существует");
            return !resource.ReceiptResources.Any();
        }

        public async Task<List<(Guid Id, string Name, string UnitName, int Amount)>>
            GetByStateWithAmountAsync(StateEnum state, CancellationToken token)
        {
            return await _context.Resources
                .AsNoTracking()
                .Include(r => r.ReceiptResources)
                .Include(r => r.MeasureUnit)
                .Where(r => r.State == state)
                .OrderBy(r=>r.Name)
                .Select(r => new ValueTuple<Guid, string, string, int>(
                    r.Id,
                    r.Name,
                    r.MeasureUnit.Name,
                    r.ReceiptResources.Sum(rr => rr.Amount)
                ))
                .ToListAsync(token);
        }

        public async Task<List<ResourceEntity>> GetActiveWithMeasureUnitAsync(CancellationToken token)
        {
            return await _context.Resources
                .Include(r => r.MeasureUnit)
                .OrderBy(r=>r.Name)
                .ThenBy(r=>r.MeasureUnit.Name)
                .ToListAsync(token);
        }
  

        public async Task<List<ResourceEntity>> FilterByMeasureUnitsAsync(List<Guid>? measureUnits, CancellationToken token)
        {
            var query = _context.Resources
                .Include(r=>r.ReceiptResources)
                .Include(r=>r.MeasureUnit)
                .AsQueryable();

            if(measureUnits != null && measureUnits.Count!=0)
            {
                query=query.Where(r => measureUnits.Contains(r.MeasureUnitId));
            }
            return await query
                .OrderBy(r => r.Name)
                .ThenBy(r=>r.MeasureUnit.Name)
                .ToListAsync(token);
        }


    }

}
