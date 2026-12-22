using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 超市管理系统.DAL;

namespace 超市管理系统.ViewModel
{
    public class AddCustomerViewModel : ViewModelBase2
    {
        private CustomerProvider customerProvider = new CustomerProvider();

        public Customer Customer { get; set; }

        public RelayCommand AddCustomerCommand => new RelayCommand(() =>
        {
            Customer = new Customer();
            if (string.IsNullOrEmpty(Customer.Name) || string.IsNullOrEmpty(Customer.Telephone))
            {
                System.Windows.MessageBox.Show("客户姓名或电话不能为空", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }
            customerProvider.Insert(Customer);
            System.Windows.MessageBox.Show("客户添加成功", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        });
    }
}
