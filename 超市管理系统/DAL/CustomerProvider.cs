using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.DAL
{

    internal class CustomerProvider : ProviderBase, IProvider<Customer>
    {
        public int Delete(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }
        public IEnumerable<Customer> GetEntities()
        {
            db.Configuration.ProxyCreationEnabled = false;
            return db.Customer.ToList();
        }
        public int Insert(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }

        public int Save()
        {
            return db.SaveChanges();
        }

        public int Update(Customer entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }
    }
}
