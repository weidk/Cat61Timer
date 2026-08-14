using System.ComponentModel;

namespace Cat61Timer
{
    /// <summary>
    /// 时间的数据
    /// </summary>
    public class TimeData
    {
        private readonly DayTime currentTime;//当前剩余的时间

        /// <summary>
        /// 本次倒计时的总秒数（用于计算任务栏进度）
        /// </summary>
        public float TotalSeconds { get; set; }

        /// <summary>
        /// 当前剩余的时间
        /// </summary>
        public DayTime CurrentTime { get { return currentTime; } }

        public TimeData()
        {
            currentTime = new DayTime(0);
            TotalSeconds = 0;
        }
    }
}
