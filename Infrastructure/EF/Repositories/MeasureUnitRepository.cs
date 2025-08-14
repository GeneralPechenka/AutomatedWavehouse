using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF.Repositories
{
    public class MeasureUnitRepository : IMeasureUnitRepository
    {

        private readonly AppDbContext _context;

        public MeasureUnitRepository(AppDbContext context)
        {
            _context = context;
        }
        /// <summary>
        /// Метод добавляет новую единицу измерения, если таковой нет в БД.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task AddAsync(MeasureUnitEntity entity, CancellationToken token)
        {
            if (entity.State == StateEnum.Archive)
            {
                throw new MeasureUnitException("Нельзя создать новую единицу измерения в состоянии \"В архиве\" ");
            }
            var exists = await IsExistsAsync(entity,token);

            if (exists)
            {
                throw new MeasureUnitException("Такая единица измерения уже существует");
            }
            
            await _context.AddAsync(entity, token);
            await _context.SaveChangesAsync(token);
        }
      
        /// <summary>
        /// Метод создаёт по переданным параметрам и добавляет новую единицу измерения, если таковой нет в БД.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="state">Состояние нового объекта. Должно быть Active</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task AddAsync(string name, StateEnum state, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name));
            }
            if (state == StateEnum.Archive)
            {
                throw new ArgumentException("Состояние не может быть \"В архиве\"", nameof(state));
            }

            var unit = new MeasureUnitEntity(name, state);
            if (await IsExistsAsync(unit, token))
            {
                throw new MeasureUnitException("Такая единица измерения уже существует!");
            }
            await _context.MeasureUnits.AddAsync(unit, token);
            await _context.SaveChangesAsync(token);
        }

        /// <summary>
        /// Метод изменяет состояние единицы измерения
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="state"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task ChangeStateAsync(Guid id, StateEnum state, CancellationToken token)
        {
            await _context.MeasureUnits.Where(m=>m.Id==id && m.State!=state).ExecuteUpdateAsync(s =>
                s.SetProperty(m => m.State, state), token);                
        }
        
        /// <summary>
        /// Метод удаляет единицу измерения, если нет связанных с ней ресурсов или ресурсов поступления.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns>true - экземпляр удалён, false - экземпляр имеет связанные записи</returns>
        public async Task<int> DeleteAsync(MeasureUnitEntity entity, CancellationToken token)
        {
            return await DeleteByIdAsync(entity.Id, token);
        }
    
        /// <summary>
        /// Метод удаляет единицу измерения из БД, если нет связанных с ней ресурсов и ресурсов поступления
        /// </summary>
        /// <param name="id">Идентификатор единицы измерения</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task<int> DeleteByIdAsync(Guid id, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);

            try
            {
                var relatedObjects = await HasRelatedObjectsAsync(id, token);
                if (relatedObjects)
                {
                    throw new MeasureUnitException("У данного объекта есть связанные ресурсы и ресурсы поступления");
                }
                var res = await _context.MeasureUnits
                    .Where(m => m.Id == id)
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
        /// Метод возвращает коллекцию всех категорий измерения.
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<MeasureUnitEntity>> GetAllAsync(CancellationToken token)
        {
            return await _context.MeasureUnits
                .AsNoTracking()
                .OrderBy(m=>m.Name)
                .ToListAsync(token);
        }
     
        /// <summary>
        /// Метод возвращает объект единицы измерения по переданному идентификатору. 
        /// </summary>
        /// <param name="id">Идентификатор единицы измерения</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task<MeasureUnitEntity> GetByIdAsync(Guid id, CancellationToken token)
        {
            return await _context.MeasureUnits
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Id == id, token)
                                 ?? throw new MeasureUnitException("Такой единицы измерения не существует");
                                 
        }
   
        /// <summary>
        /// Метод возвращает объект единицы измерения по переданному наименованию. 
        /// </summary>
        /// <param name="name">Наименование единицы измерения.</param>
        /// <param name="token"></param>
        /// <returns></returns>
        /// <exception cref="MeasureUnitException"></exception>
        public async Task<MeasureUnitEntity> GetByNameAsync(string name, CancellationToken token)
        {
            return await _context.MeasureUnits
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Name == name, token)
                                 ?? throw new MeasureUnitException("Такой единицы измерения не существует");
        }

        /// <summary>
        /// Метод возвращает коллекцию объектов, у которых свойство состояния соответствует переданному.
        /// </summary>
        /// <param name="state">Состояние, по которому происходит фильтрация.</param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<List<MeasureUnitEntity>> GetByStateAsync(StateEnum state, CancellationToken token)
        {
            return await _context.MeasureUnits
                .AsNoTracking()
                .Where(m=>m.State==state)
                .OrderBy(m=>m.Name)
                .ToListAsync(token);
        }
    
        /// <summary>
        /// Метод обновляет свойства объекта, кроме Id и State, и сохраняет в БД.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(MeasureUnitEntity entity, CancellationToken token)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(token);
            try
            {
                var res = await _context.MeasureUnits
                    .Where(m => m.Id == entity.Id)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(m => m.Name, entity.Name), token);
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
        /// Метод проверяет, существует ли у данного объекта единицы измерения связанные с ней ресурсы.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="token"></param>
        /// <returns>true - если связанные ресурсы есть, false - если связанных ресурсов нет</returns>
        private async Task<bool> HasRelatedObjectsAsync(Guid id, CancellationToken token)
        {
            var query1 = _context.Resources
               .Where(r => r.MeasureUnitId == id)
               .Select(r => 1);
            var query2 = _context.ReceiptResources
                .Where(rr => rr.MeasureUnitId == id)
                .Select(r => 1);

            return await query1.Union(query2).AnyAsync(token);
        }
   
        /// <summary>
        /// Проверка существования в БД передаваемого объекта.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="token"></param>
        /// <returns>true - объект существует в БД, false - объекта в БД не существует</returns>
        private async Task<bool> IsExistsAsync(MeasureUnitEntity entity, CancellationToken token)
        {
            return await _context.MeasureUnits
                .AnyAsync(m => m.Id == entity.Id || m.Name == entity.Name);
        }
    }
}
