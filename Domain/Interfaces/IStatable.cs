using Domain.Entities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IStatable<T> where T : class
    {
        Task ChangeStateAsync(Guid id, StateEnum state, CancellationToken token);
        Task<List<T>> GetByStateAsync(StateEnum state, CancellationToken token);
    }
}
