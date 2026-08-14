using System;
using System.IO;
using System.Windows;

namespace Cat61Timer
{
    /// <summary>
    /// 保存&读取 系统
    /// 存到一个简单的文本文件（%AppData%\Cat61Timer\settings.txt），
    /// 记住：上次设置的时间、窗口的位置。
    /// </summary>
    public class SaveSystem
    {
        private static string FolderPath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Cat61Timer");
            }
        }

        private static string FilePath
        {
            get { return Path.Combine(FolderPath, "settings.txt"); }
        }


        #region 公开方法

        /// <summary>
        /// 保存
        /// </summary>
        public void Save()
        {
            try
            {
                SettingData setting = AppManager.AppDatas.SettingData;
                MainWindow window = AppManager.MainWindow;

                //窗口的位置（最小化时拿到的是还原前的位置，没问题）
                double left = window.Left;
                double top = window.Top;

                string content =
                    "hours=" + setting.Hours + Environment.NewLine +
                    "minutes=" + setting.Minutes + Environment.NewLine +
                    "left=" + left + Environment.NewLine +
                    "top=" + top + Environment.NewLine;

                Directory.CreateDirectory(FolderPath);
                File.WriteAllText(FilePath, content);
            }
            catch (Exception)
            {
                //保存失败就算了，不影响使用
            }
        }

        /// <summary>
        /// 读取
        /// </summary>
        public void Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return;

                string[] lines = File.ReadAllLines(FilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split(new[] { '=' }, 2);
                    if (parts.Length != 2) continue;

                    string key = parts[0].Trim();
                    string value = parts[1].Trim();

                    switch (key)
                    {
                        case "hours":
                            AppManager.AppDatas.SettingData.Hours = Tools.Clamp(SafeParse(value), 0, 9);
                            break;
                        case "minutes":
                            AppManager.AppDatas.SettingData.Minutes = Tools.Clamp(SafeParse(value), 0, 59);
                            break;
                        case "left":
                            double left;
                            if (double.TryParse(value, out left))
                                AppManager.AppDatas.SettingData.WindowLeft = left;
                            break;
                        case "top":
                            double top;
                            if (double.TryParse(value, out top))
                                AppManager.AppDatas.SettingData.WindowTop = top;
                            break;
                    }
                }
            }
            catch (Exception)
            {
                //读取失败就用默认值
            }
        }
        #endregion


        #region 私有方法
        private int SafeParse(string text)
        {
            int number;
            int.TryParse(text, out number);
            return number;
        }
        #endregion
    }
}
