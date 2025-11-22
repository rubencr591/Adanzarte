using Adanzarte.Core.Models;

namespace Adanzarte.Core;

using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAlumnoRepository
{
    Task<int> CreateAsync(Alumno alumno);
    Task<Alumno?> GetByIdAsync(int id);
    Task<IEnumerable<Alumno>> GetAllAsync();
    Task UpdateAsync(Alumno alumno);
    Task DeleteAsync(int id);
}