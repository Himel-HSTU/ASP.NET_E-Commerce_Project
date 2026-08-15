using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace E_Commerce.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        // T - will be the model class, for example: Category, Product, etc.
         IEnumerable<T> GetAll();
         T Get(Expression<Func<T, bool>> filter);
        void Add(T entity);
        //void Update(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entity);


    }
}   
