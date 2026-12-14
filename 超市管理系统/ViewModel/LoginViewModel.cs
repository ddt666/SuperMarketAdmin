using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.ViewModel
{
    public class LoginViewModel : ViewModelBase
    {
        /// <summary>
        /// 当前用户，只读
        /// </summary>
        public AppData AppData => AppData._lazyInstance.Value;
    }
}
