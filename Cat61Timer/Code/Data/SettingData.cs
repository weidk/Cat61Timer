using System.ComponentModel;

namespace Cat61Timer
{
    /// <summary>
    /// 设置的数据（需要记住的东西）
    /// </summary>
    public class SettingData : INotifyPropertyChanged
    {
        private int hours;//上次设置的小时数
        private int minutes;//上次设置的分钟数
        private double windowLeft;//上次窗口的位置X
        private double windowTop;//上次窗口的位置Y

        public int Hours
        {
            get { return hours; }
            set { hours = value; PropertyChange("Hours"); }
        }

        public int Minutes
        {
            get { return minutes; }
            set { minutes = value; PropertyChange("Minutes"); }
        }

        public double WindowLeft
        {
            get { return windowLeft; }
            set { windowLeft = value; PropertyChange("WindowLeft"); }
        }

        public double WindowTop
        {
            get { return windowTop; }
            set { windowTop = value; PropertyChange("WindowTop"); }
        }

        public SettingData()
        {
            hours = 0;
            minutes = 25;
            windowLeft = double.NaN;
            windowTop = double.NaN;
        }


        #region 数据绑定 - 更新方法
        private void PropertyChange(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        #endregion
    }
}
