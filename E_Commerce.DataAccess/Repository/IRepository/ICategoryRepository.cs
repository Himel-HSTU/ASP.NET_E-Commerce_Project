using E_Commerce.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.DataAccess.Repository.IRepository
{
    public interface ICategoryRepository : IRepository<Category> 
    {
        void Update(Category obj);
        void Save();
    }
}
