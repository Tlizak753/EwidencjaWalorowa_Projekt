using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace Projekt_APP.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(DbContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll() => DbSet.ToList();

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate) => DbSet.Where(predicate).ToList();

        public T GetById(object id) => DbSet.Find(id);

        public void Insert(T obj) => DbSet.Add(obj);

        public void Update(T obj)
        {
            DbSet.Attach(obj);
            Context.Entry(obj).State = EntityState.Modified;
        }

        public void Delete(object id)
        {
            T existing = DbSet.Find(id);
            if (existing != null) DbSet.Remove(existing);
        }
    }
}