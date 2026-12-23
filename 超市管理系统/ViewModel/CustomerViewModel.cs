using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using 超市管理系统.DAL;
using 超市管理系统.View;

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

        public RelayCommand<UserControl> OpenAddCommand => new RelayCommand<UserControl>((view) =>
        {
            //在这里执行打开添加顾客窗口的逻辑
            //例如，创建并显示一个新的窗口
            AddCustomerView addCustomerWindow = new AddCustomerView();
            if (addCustomerWindow.ShowDialog().Value == true)
            {
                //在添加顾客窗口关闭后，重新加载顾客列表
                CustomerList = customerProvider.GetEntities().ToList();
            }
            

        });
    }
}
