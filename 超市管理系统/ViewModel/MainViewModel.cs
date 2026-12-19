using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System;
using 超市管理系统.View;

namespace 超市管理系统.ViewModel
{
    /// <summary>
    /// This class contains properties that the main View can data bind to.
    /// <para>
    /// Use the <strong>mvvminpc</strong> snippet to add bindable properties to this ViewModel.
    /// </para>
    /// <para>
    /// You can also use Blend to data bind with the tool's support.
    /// </para>
    /// <para>
    /// See http://www.galasoft.ch/mvvm
    /// </para>
    /// </summary>
    public class MainViewModel : ViewModelBase2
    {
        
        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel()
        {
            ////if (IsInDesignMode)
            ////{
            ////    // Code runs in Blend --> create design time data.
            ////}
            ////else
            ////{
            ////    // Code runs "for real"
            ////}
            ///
            CurrentView = new IndexView();
        }

        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set => Set(ref _currentView, value);
        }

        /// <summary>
        /// 点击菜单按钮时，切换主内容区的内容
        /// </summary>
        public RelayCommand<string> NavigateCommand => new RelayCommand<string>((viewName) =>
        {
            if (string.IsNullOrWhiteSpace(viewName)) return;

            var type = Type.GetType($"超市管理系统.View.{viewName}");
            if (type == null) return;

            CurrentView = Activator.CreateInstance(type);
        });
    }
}