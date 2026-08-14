using System;
using System.Windows.Threading;

namespace Cat61Timer
{
    /// <summary>
    /// 时间的系统（核心倒计时）
    ///
    /// 和原版 Easy Cat Timer 的区别：
    /// 原版每次 Tick「减1秒」，UI卡顿时会掉秒；
    /// 这里的做法是「记住截止时间点」，每次 Tick 用 DateTime.Now 换算剩余时间，
    /// 就算UI卡了，时间也是准的。
    /// </summary>
    public class TimeSystem
    {
        private DispatcherTimer timer;//UI定时器（只负责刷新显示）
        private DateTime endTime;//截止的时间点
        private float remainSecondsWhenPaused;//暂停那一刻，剩余的秒数


        #region 构造方法
        public TimeSystem()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(200);//200毫秒刷新一次，秒数跳变更及时
            timer.Tick += TimerOnTick;
        }
        #endregion


        #region 公开方法

        /// <summary>
        /// 开始倒计时
        /// </summary>
        /// <param name="_totalSeconds">倒计时的总秒数</param>
        public void Start(float _totalSeconds)
        {
            if (_totalSeconds <= 0) return;

            //记录总时长 & 截止时间
            AppManager.AppDatas.TimeData.TotalSeconds = _totalSeconds;
            endTime = DateTime.Now.AddSeconds(_totalSeconds);

            //修改状态
            AppManager.AppDatas.StateData.CurrentState = StateType.Run;
            UpdateUi(_totalSeconds);

            timer.Start();
        }

        /// <summary>
        /// 暂停倒计时
        /// </summary>
        public void Pause()
        {
            if (AppManager.AppDatas.StateData.CurrentState != StateType.Run) return;

            remainSecondsWhenPaused = GetRemainSeconds();
            AppManager.AppDatas.StateData.CurrentState = StateType.Pause;
            timer.Stop();

            UpdateTaskbar(paused: true);
        }

        /// <summary>
        /// 继续倒计时（取消暂停）
        /// </summary>
        public void Resume()
        {
            if (AppManager.AppDatas.StateData.CurrentState != StateType.Pause) return;

            endTime = DateTime.Now.AddSeconds(remainSecondsWhenPaused);
            AppManager.AppDatas.StateData.CurrentState = StateType.Run;
            timer.Start();
        }

        /// <summary>
        /// 重置（回到设时界面）
        /// </summary>
        public void Reset()
        {
            timer.Stop();
            AppManager.AppDatas.StateData.CurrentState = StateType.None;
            AppManager.AppDatas.TimeData.CurrentTime.TotalSeconds = 0;

            UpdateTaskbar(clear: true);
            UpdateTitle();
        }
        #endregion


        #region 私有方法 -[定时器事件]
        private void TimerOnTick(object sender, EventArgs e)
        {
            float remain = GetRemainSeconds();

            //如果时间到了
            if (remain <= 0)
            {
                timer.Stop();

                AppManager.AppDatas.TimeData.CurrentTime.TotalSeconds = 0;
                AppManager.AppDatas.StateData.CurrentState = StateType.Finished;//开饭！

                UpdateTaskbar(finished: true);
                UpdateTitle();

                //弹出[时间到]通知弹窗（屏幕上方居中 + 闪动）
                AppManager.AppSystems.NotificationSystem.Show();
                return;
            }

            UpdateUi(remain);
        }
        #endregion


        #region 私有方法 -[更新显示]

        /// <summary>
        /// 获取剩余的秒数
        /// </summary>
        private float GetRemainSeconds()
        {
            return (float)(endTime - DateTime.Now).TotalSeconds;
        }

        /// <summary>
        /// 更新UI（时钟文字、任务栏进度条、窗口标题）
        /// </summary>
        private void UpdateUi(float _remainSeconds)
        {
            //更新时钟显示（会通过数据绑定自动刷新UI）
            AppManager.AppDatas.TimeData.CurrentTime.TotalSeconds = _remainSeconds;

            //更新任务栏进度条
            float total = AppManager.AppDatas.TimeData.TotalSeconds;
            if (total > 0)
            {
                float progress = (total - _remainSeconds) / total;
                UpdateTaskbar();
                AppManager.MainWindow.taskbarItemInfo.ProgressValue = Tools.Clamp((int)(progress * 100), 0, 100) / 100f;
            }

            //更新窗口标题（任务栏上能看到剩余时间）
            UpdateTitle();
        }

        /// <summary>
        /// 更新窗口标题
        /// </summary>
        private void UpdateTitle()
        {
            switch (AppManager.AppDatas.StateData.CurrentState)
            {
                case StateType.Run:
                case StateType.Pause:
                    AppManager.MainWindow.Title =
                        AppManager.AppDatas.TimeData.CurrentTime.TimeText + " - 小61计时器";
                    break;

                default:
                    AppManager.MainWindow.Title = "小61计时器";
                    break;
            }
        }

        /// <summary>
        /// 更新任务栏进度条的状态（颜色）
        /// </summary>
        private void UpdateTaskbar(bool paused = false, bool finished = false, bool clear = false)
        {
            var taskbar = AppManager.MainWindow.taskbarItemInfo;

            if (clear)
            {
                taskbar.ProgressState = System.Windows.Shell.TaskbarItemProgressState.None;
                taskbar.ProgressValue = 0;
            }
            else if (finished)
            {
                taskbar.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Error;//红色：开饭了！
                taskbar.ProgressValue = 1;
            }
            else if (paused)
            {
                taskbar.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Paused;//黄色：暂停
            }
            else
            {
                taskbar.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Normal;//绿色：进行中
            }
        }
        #endregion
    }
}
