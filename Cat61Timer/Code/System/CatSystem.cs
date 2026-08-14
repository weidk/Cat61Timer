using System;
using System.Windows.Threading;

namespace Cat61Timer
{
    /// <summary>
    /// 小61的表情系统
    /// 负责把「计时状态」翻译成「猫咪表情」，并处理临时的表情（比如生气一下）。
    /// </summary>
    public class CatSystem
    {
        private DispatcherTimer moodTimer;//临时表情的计时器（过一会儿自动恢复正常表情）


        #region 构造方法
        public CatSystem()
        {
            moodTimer = new DispatcherTimer();
            moodTimer.Interval = TimeSpan.FromSeconds(1.2);
            moodTimer.Tick += MoodTimerOnTick;

            //监听状态的变化：状态一变，表情也要跟着变
            AppManager.AppDatas.StateData.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == "CurrentState")
                {
                    ResetToBaseMood();
                }
            };
        }
        #endregion


        #region 公开方法

        /// <summary>
        /// 播放一个临时表情（比如：生气、玩耍）
        /// 过一会儿会自动恢复成当前状态对应的表情
        /// </summary>
        public void PlayTempMood(CatMood mood)
        {
            moodTimer.Stop();
            AppManager.AppDatas.StateData.CatMood = mood;
            moodTimer.Start();
        }
        #endregion


        #region 私有方法

        //当临时表情的时间到了：恢复成正常表情
        private void MoodTimerOnTick(object sender, EventArgs e)
        {
            moodTimer.Stop();
            ResetToBaseMood();
        }

        /// <summary>
        /// 恢复成「当前计时状态」对应的表情
        /// </summary>
        private void ResetToBaseMood()
        {
            CatMood baseMood = GetBaseMood(AppManager.AppDatas.StateData.CurrentState);
            AppManager.AppDatas.StateData.CatMood = baseMood;
        }

        /// <summary>
        /// 计时状态 → 猫咪表情 的对照表
        /// </summary>
        private CatMood GetBaseMood(StateType state)
        {
            switch (state)
            {
                case StateType.Run:      //倒计时中：奔向罐罐
                    return CatMood.Hungry;
                case StateType.Pause:    //暂停中：打盹
                    return CatMood.Sleep;
                case StateType.Finished: //完成了：开饭！
                    return CatMood.Eat;
                default:                 //空闲：闲趴
                    return CatMood.Idle;
            }
        }
        #endregion
    }
}
