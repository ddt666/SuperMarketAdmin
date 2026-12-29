using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using 超市管理系统.DAL;

namespace 超市管理系统.ViewModel
{
    public class EditCustomerViewModel:ViewModelBase2
    {
        private CustomerProvider customerProvider=new CustomerProvider();
        private Customer _customer;
        public Customer Customer
        {
            get { return _customer; }
            set { Set(ref _customer, value); }
        }
        public RelayCommand<Window> OKCommand => new RelayCommand<Window>((view) =>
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
            //Customer.InsertDate = DateTime.Now;
            int count = customerProvider.Update(Customer);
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
