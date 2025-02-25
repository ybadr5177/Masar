using DAL.entiti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.IGenericRepository
{
    public interface IGenericRepository<T> where T : BaseEntiti
    {
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);
    }
}
