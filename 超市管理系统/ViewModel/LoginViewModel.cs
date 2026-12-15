using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 超市管理系统.DAL;
using 超市管理系统.View;

namespace 超市管理系统.ViewModel
{
    public class LoginViewModel : ViewModelBase2
    {
        MemberProvider memberProvider = new MemberProvider();
        /// <summary>
        /// 当前用户，只读
        /// </summary>
        

        private Member _member = new Member(){Name="admin", Password = "1" };

        public Member Member
        {
            get { return _member; }
            set { _member = value; RaisePropertyChanged(nameof(Member)); }
        }


        #region commands
        /// <summary>
        /// 登录命令
        /// </summary>
        //public RelayCommand LoginCommand
        //{
        //    get
        //    {
        //        return new RelayCommand(() => { });
        //    }
        //}
        public RelayCommand<LoginView> LoginCommand => new RelayCommand<LoginView>((view) => { 
            if (string.IsNullOrEmpty(Member.Name) || string.IsNullOrEmpty(Member.Password))
            {
                System.Windows.MessageBox.Show("用户名或密码不能为空","提示",System.Windows.MessageBoxButton.OK,System.Windows.MessageBoxImage.Warning);
                return;
            }

            var model = memberProvider.GetEntities().FirstOrDefault(m => m.Name == Member.Name && m.Password == Member.Password);
            
            if (model == null)
            {
                System.Windows.MessageBox.Show("用户名或密码错误","提示",System.Windows.MessageBoxButton.OK,System.Windows.MessageBoxImage.Warning);
                return;
            }
            AppData.CurrentMember = model;
            
            new MainWindow().Show();
            view.Close();

        });
        // 退出命令
        public RelayCommand<LoginView> ExitCommand
        {
            get
            {
                return new RelayCommand<LoginView>((view) =>
                {
                    view.Close();
                    //Environment.Exit(0);

                });

            }
        }

        #endregion

    }
}
