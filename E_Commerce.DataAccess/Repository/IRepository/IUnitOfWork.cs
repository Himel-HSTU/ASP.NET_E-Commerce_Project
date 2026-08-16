using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        IProductRepository Product { get; } 
        void Save();
    }
}
