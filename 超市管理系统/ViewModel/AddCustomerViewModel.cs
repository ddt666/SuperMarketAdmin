using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using 超市管理系统.DAL;

namespace 超市管理系统.ViewModel
{
    public class AddCustomerViewModel : ViewModelBase2
    {
        private CustomerProvider customerProvider = new CustomerProvider();



        private Customer _customer;
        public Customer Customer
        {
            get { return _customer; }
            set { _customer = value; RaisePropertyChanged(); }
        }

        public RelayCommand<Window> LoadedCommand => new RelayCommand<Window>((view) =>
        {
            Customer = new Customer();

        });

        public RelayCommand<Window> AddCommand => new RelayCommand<Window>((view) =>
        {
            if (string.IsNullOrWhiteSpace(Customer.Name))
            {
                MessageBox.Show("请输入客户姓名");
                return;
            }
            if (string.IsNullOrWhiteSpace(Customer.Telephone))
            {
                MessageBox.Show("请输入客户电话");
                return;
            }
            Customer.InsertDate =DateTime.Now;
            int count =customerProvider.Insert(Customer);
            if (count <= 0)
            {

                MessageBox.Show("添加失败,");
                return;
            }
            MessageBox.Show("添加成功");
            view.DialogResult = true;
            view.Close();
        });

        public RelayCommand<Window> CancelCommand => new RelayCommand<Window>((view) =>
        {

            view.Close();
        });
    }
}
