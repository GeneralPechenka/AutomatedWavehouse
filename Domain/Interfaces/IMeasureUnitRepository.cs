using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IMeasureUnitRepository : IRepository<MeasureUnitEntity>, IStatable<MeasureUnitEntity>
    {
        Task AddAsync(string name, StateEnum state, CancellationToken token );
        Task<MeasureUnitEntity> GetByNameAsync(string name, CancellationToken token);
    }
}
