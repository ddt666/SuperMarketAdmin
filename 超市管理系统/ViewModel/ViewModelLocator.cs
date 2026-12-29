/*
  In App.xaml:
  <Application.Resources>
      <vm:ViewModelLocator xmlns:vm="clr-namespace:超市管理系统"
                           x:Key="Locator" />
  </Application.Resources>
  
  In the View:
  DataContext="{Binding Source={StaticResource Locator}, Path=ViewModelName}"

  You can also use Blend to do all this with the tool's support.
  See http://www.galasoft.ch/mvvm
*/

using CommonServiceLocator;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Ioc;


namespace 超市管理系统.ViewModel
{
    /// <summary>
    /// This class contains static references to all the view models in the
    /// application and provides an entry point for the bindings.
    /// </summary>
    public class ViewModelLocator
    {
        public static void Cleanup()
        {
            // TODO Clear the ViewModels
        }
        /// <summary>
        /// Initializes a new instance of the ViewModelLocator class.
        /// </summary>
        public ViewModelLocator()
        {
            ServiceLocator.SetLocatorProvider(() => SimpleIoc.Default);

            ////if (ViewModelBase.IsInDesignModeStatic)
            ////{
            ////    // Create design time view services and models
            ////    SimpleIoc.Default.Register<IDataService, DesignDataService>();
            ////}
            ////else
            ////{
            ////    // Create run time view services and models
            ////    SimpleIoc.Default.Register<IDataService, DataService>();
            ////}

            SimpleIoc.Default.Register<MainViewModel>();
            SimpleIoc.Default.Register<LoginViewModel>();
            SimpleIoc.Default.Register<IndexViewModel>();
            SimpleIoc.Default.Register<OrderViewModel>();
            SimpleIoc.Default.Register<GoodsViewModel>();
            SimpleIoc.Default.Register<CustomerViewModel>();
            SimpleIoc.Default.Register<SettingViewModel>();
            SimpleIoc.Default.Register<InStorageViewModel>();
            SimpleIoc.Default.Register<OutStorageViewModel>();
            SimpleIoc.Default.Register<MemberViewModel>();
            SimpleIoc.Default.Register<SupplierViewModel>();
            SimpleIoc.Default.Register<OrderDetailViewModel>();
            SimpleIoc.Default.Register<AddCustomerViewModel>();
            SimpleIoc.Default.Register<EditCustomerViewModel>();


        }

        /// <summary>
        /// main是一个属性，Main的类型是MainViewModel
        /// </summary>
        public MainViewModel Main
        {
            get
            {
                return ServiceLocator.Current.GetInstance<MainViewModel>();
            }
        }

        /// <summary>
        /// 登录界面是一个属性，LoginViewModel的类型是LoginViewModel
        /// </summary>
        public LoginViewModel LoginViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<LoginViewModel>();
            }
        }

        public IndexViewModel IndexViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IndexViewModel>();
            }
        }

        public OrderViewModel OrderViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<OrderViewModel>();
            }
        }

        public GoodsViewModel GoodsViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<GoodsViewModel>();
            }
        }

        public CustomerViewModel CustomerViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<CustomerViewModel>();
            }
        }

        public SettingViewModel SettingViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<SettingViewModel>();
            }
        }

        public InStorageViewModel InStorageViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<InStorageViewModel>();
            }
        }
        public OutStorageViewModel OutStorageViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<OutStorageViewModel>();
            }
        }
        public MemberViewModel MemberViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<MemberViewModel>();
            }
        }
        public SupplierViewModel SupplierViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<SupplierViewModel>();
            }
        }
        public OrderDetailViewModel OrderDetailViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<OrderDetailViewModel>();
            }
        }

        public AddCustomerViewModel AddCustomerViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<AddCustomerViewModel>();
            }
        }

        public EditCustomerViewModel EditCustomerViewModel
        {
            get
            {
                return ServiceLocator.Current.GetInstance<EditCustomerViewModel>();
            }
        }

    }
}