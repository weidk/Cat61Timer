using System.Windows;

namespace Cat61Timer
{
    /// <summary>
    /// App的管理类（入口类）
    /// 参考 Easy Cat Timer 的 AppManager 结构：
    /// 集中持有「窗口、数据、子系统」，方便各处互访。
    /// </summary>
    public static class AppManager
    {
        private static App mainApp;
        private static MainWindow mainWindow;

        /* 数据 */
        private static AppDatas appDatas;

        /* 子系统 */
        private static AppSystems appSystems;


        #region 公开属性
        public static App MainApp { get { return mainApp; } set { mainApp = value; } }

        public static MainWindow MainWindow { get { return mainWindow; } set { mainWindow = value; } }

        public static AppDatas AppDatas { get { return appDatas; } }

        public static AppSystems AppSystems { get { return appSystems; } }
        #endregion


        #region 初始化
        /// <summary>
        /// 启动程序（在任何窗口加载之前）
        /// </summary>
        public static void Awake()
        {
            appDatas = new AppDatas();
            appSystems = new AppSystems();

            //读取存档（上次的设置、窗口位置）
            appSystems.SaveSystem.Load();
        }

        /// <summary>
        /// 初始化程序（在主窗口加载之后）
        /// </summary>
        public static void Start()
        {
            //数据绑定赋值：整个主窗口的数据上下文
            MainWindow.DataContext = AppDatas;
        }

        /// <summary>
        /// 退出程序
        /// </summary>
        public static void Exit()
        {
            //保存设置
            appSystems.SaveSystem.Save();
        }
        #endregion
    }
}
