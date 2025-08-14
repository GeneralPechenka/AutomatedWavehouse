using Domain.DTO;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IResourceRepository : IRepository<ResourceEntity>, IStatable<ResourceEntity>
    {
        Task AddAsync(string name, Guid measureId, CancellationToken token);
        Task<bool> CanDeleteAsync(Guid id, CancellationToken token);
        Task<List<(Guid Id, string Name, string UnitName, int Amount)>> 
            GetByStateWithAmountAsync(StateEnum state, CancellationToken token);
        Task<(Guid Id, string Name, StateEnum State, string UnitName, int Amount)> 
            GetByIdWithAmountAsync(Guid id, CancellationToken token);
        Task<List<ResourceEntity>> GetActiveWithMeasureUnitAsync(CancellationToken token);
        Task<List<ResourceEntity>> FilterByMeasureUnitsAsync(List<Guid>? measureUnits, CancellationToken token);
    }
}
