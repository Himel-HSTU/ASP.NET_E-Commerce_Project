using E_Commerce.DataAccess.Data;
using E_Commerce.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;
namespace E_Commerce.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepository Category { get; private set; }

        public IProductRepository Product { get; private set; }

        private ApplicationDbContext _db;
        public UnitOfWork(ApplicationDbContext db) 
        {
            _db = db;
            Category = new CategoryRepository(_db);
            Product = new ProductRepository(_db);
        }

        public void Save()
        {
             _db.SaveChanges();
        }
    }
}
