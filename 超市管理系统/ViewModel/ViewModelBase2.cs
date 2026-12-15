using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 超市管理系统.ViewModel
{
    public class ViewModelBase2:ViewModelBase
    {
        public AppData AppData => AppData._lazyInstance.Value;
    }
}
