using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.DAL
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class ProviderBase
    {
        //对ShoppingDBEntities的实例化
        protected ShoppingDBEntities db = new ShoppingDBEntities();
    }
}
