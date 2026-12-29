using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.DAL
{
    public class ProductProvider : ProviderBase, IProvider<Product>
    {
        /// <summary>
        /// 删除指定商品
        /// </summary>
        /// <param name="entity"> </param>
        /// <returns> </returns>
        public int Delete(Product entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Deleted;
            return db.SaveChanges();
        }

        /// <summary>
        /// 获取所有商品
        /// </summary>
        /// <returns>  </returns>
        public IEnumerable<Product> GetEntities()
        {
            db.Configuration.ProxyCreationEnabled = false;
            return db.Product.ToList();
        }

    
        public int Insert(Product entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Added;
            return db.SaveChanges();
        }
        public int Update(Product entity)
        {
            db.Entry(entity).State = System.Data.Entity.EntityState.Modified;
            return db.SaveChanges();
        }

        public int Save()
        {
            return db.SaveChanges();
        }
    }
}
