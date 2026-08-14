using System;
using System.Windows;

namespace Cat61Timer
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        //当程序启动完成时，触发此方法
        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            AppManager.MainApp = this;
            AppManager.Awake();

            //兜底：任何未处理的异常，都写到日志文件里（方便排查问题）
            DispatcherUnhandledException += (s, args) =>
            {
                try
                {
                    string logPath = System.IO.Path.Combine(
                        System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData),
                        "Cat61Timer", "crash.log");
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(logPath));
                    System.IO.File.AppendAllText(logPath,
                        "[" + DateTime.Now + "]" + Environment.NewLine +
                        args.Exception + Environment.NewLine + Environment.NewLine);
                }
                catch { }
                Shutdown();
            };
        }

        //当程序退出时，触发此方法
        private void Application_Exit(object sender, ExitEventArgs e)
        {
            AppManager.Exit();
        }
    }
}
