using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 超市管理系统.DAL;

namespace 超市管理系统.ViewModel
{
    public class CustomerViewModel : ViewModelBase2
    {
        private CustomerProvider customerProvider = new CustomerProvider();

        private List<Customer> _customerList;

        public List<Customer> CustomerList
        {
            get { return _customerList; }
            set { _customerList = value;  RaisePropertyChanged(); }
        }

        public RelayCommand LoadedCommand => new RelayCommand(() =>
        {
            //在这里执行加载数据的逻辑
            //例如，调用服务获取数据并更新视图模型的属性
            CustomerList = customerProvider.GetEntities().ToList();
        });
    }
}
