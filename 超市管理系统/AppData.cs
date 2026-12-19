using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using 超市管理系统.DAL;

namespace 超市管理系统
{
    public class AppData : ObservableObject
    {
        // 单例
        // Lazy<T> 默认构造就是线程安全，.NET Framework 4.0+ 就支持
        public static  Lazy<AppData> _lazyInstance = new Lazy<AppData>(() => new AppData());

        /// <summary>
        /// 当前登录的用户
        /// </summary>
        public Member CurrentMember { get;  set; }=new Member();

        public string FullTitle => Title + "管理系统";
        public string Title  => "XX超市";
        //public string Title => "超市管理系统";

        public SolidColorBrush BackGroundColor => new SolidColorBrush(Color.FromRgb(46, 46, 46));

        public SolidColorBrush ForeGroundColor => new SolidColorBrush(Color.FromRgb(255, 255, 255));
    }
}
