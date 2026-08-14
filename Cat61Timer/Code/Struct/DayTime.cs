using System;
using System.ComponentModel;

namespace Cat61Timer
{
    /// <summary>
    /// 一段时间：时、分、秒（参考 Easy Cat Timer 的 DayTime，简化并修正了 == 运算符的bug）
    /// </summary>
    public class DayTime : INotifyPropertyChanged
    {
        private int hour;//时
        private int minute;//分
        private float second;//秒
        private float totalSeconds;//总秒数（单一数据源，时分秒都由它换算）

        #region 公开属性

        /// <summary>时</summary>
        public int Hour
        {
            get { return hour; }
            set { SetTotalSeconds(totalSeconds + (value - hour) * 3600f); }
        }

        /// <summary>分</summary>
        public int Minute
        {
            get { return minute; }
            set { SetTotalSeconds(totalSeconds + (value - minute) * 60f); }
        }

        /// <summary>秒</summary>
        public float Second
        {
            get { return second; }
            set { SetTotalSeconds(totalSeconds + (value - second)); }
        }

        /// <summary>总秒数</summary>
        public float TotalSeconds
        {
            get { return totalSeconds; }
            set { SetTotalSeconds(value); }
        }

        /// <summary>
        /// 显示用的字符串：「时:分:秒」（例如 2:05:00，时为一位数）
        /// </summary>
        public string TimeText
        {
            get
            {
                int totalSec = (int)Math.Floor(totalSeconds);//剩余的整秒数
                if (totalSec < 0) totalSec = 0;

                int h = totalSec / 3600;
                int m = (totalSec % 3600) / 60;
                int s = totalSec % 60;

                return h.ToString("0") + ":" + m.ToString("00") + ":" + s.ToString("00");
            }
        }

        #endregion

        #region 构造方法

        public DayTime(float _totalSeconds)
        {
            SetTotalSeconds(_totalSeconds);
        }

        public DayTime(int _hour, int _minute, float _second)
        {
            SetTotalSeconds(_hour * 3600 + _minute * 60 + _second);
        }

        #endregion

        #region 公开方法

        /// <summary>
        /// 添加/减少 秒数
        /// </summary>
        public void AddOrRemoveSeconds(float changeSeconds)
        {
            SetTotalSeconds(totalSeconds + changeSeconds);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 设置总秒数，并重新换算 时分秒
        /// </summary>
        private void SetTotalSeconds(float _totalSeconds)
        {
            if (_totalSeconds < 0) _totalSeconds = 0;

            totalSeconds = _totalSeconds;
            hour = (int)(totalSeconds / 3600f);
            minute = (int)((totalSeconds - hour * 3600f) / 60f);
            second = totalSeconds - hour * 3600f - minute * 60f;

            //通知UI更新
            PropertyChange("TimeText");
        }

        #endregion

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
