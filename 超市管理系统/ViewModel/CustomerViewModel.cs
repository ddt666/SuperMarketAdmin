using CommonServiceLocator;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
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
            set { Set(ref _customerList, value); }
        }

        private Customer _customer;

        /// <summary>
        /// 当前选中的顾客
        /// </summary>
        public Customer Customer
        {
            get { return _customer; }
            set
            {
                Set(ref _customer, value);
            }
        }


        public RelayCommand LoadedCommand => new RelayCommand(() =>
        {
            //在这里执行加载数据的逻辑
            //例如，调用服务获取数据并更新视图模型的属性
            CustomerList = customerProvider.GetEntities().ToList();
            Customer = null;
        });

        /// <summary>
        /// 添加顾客
        /// </summary>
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


        public RelayCommand<UserControl> DeleteCommand => new RelayCommand<UserControl>((view) =>
        {
            if (Customer == null)
            {
                MessageBox.Show("请选择要删除的顾客");
                return;
            }
            if (MessageBox.Show($"确定要删除{Customer.Name}吗？", "删除确认", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int count = customerProvider.Delete(Customer);
                if (count <= 0)
                {
                    MessageBox.Show("删除失败");
                    return;
                }
                MessageBox.Show("删除成功");
                CustomerList = customerProvider.GetEntities().ToList();
            }
        });

        public RelayCommand<UserControl> SaveCommand => new RelayCommand<UserControl>((view) =>
        {
            int count = customerProvider.Save();
            if (count <= 0)
            {
                MessageBox.Show("保存失败");
                return;
            }
            MessageBox.Show("保存成功");
            CustomerList = customerProvider.GetEntities().ToList();
        });


        //EditCommand
        public RelayCommand<UserControl> EditCommand => new RelayCommand<UserControl>(view =>
        {
            if (Customer == null)
                return;
            var vm = ServiceLocator.Current.GetInstance<EditCustomerViewModel>();
            vm.Customer = Customer;
            //在这里执行打开添加顾客窗口的逻辑
            //例如，创建并显示一个新的窗口
            EditCustomerView editCustomerWindow = new EditCustomerView();
            if (editCustomerWindow.ShowDialog().Value == true)
            {
                //在添加顾客窗口关闭后，重新加载顾客列表
                CustomerList = customerProvider.GetEntities().ToList();
            }


        });
    }
}
