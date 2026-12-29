using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.DAL
{
    // 增删改查接口
    internal interface IProvider<T> where T : class
    {
        // 增加
        int Insert(T entity);
        // 删除
        int Delete(T entity);
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        int Update(T entity);
        /// <summary>
        /// 获取所有实体
        /// </summary>
        /// <returns></returns>
        IEnumerable<T> GetEntities();

        int Save();
    }
}
