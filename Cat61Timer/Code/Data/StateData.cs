using System.ComponentModel;

namespace Cat61Timer
{
    /// <summary>
    /// 状态的数据（计时状态 + 小61的表情）
    /// </summary>
    public class StateData : INotifyPropertyChanged
    {
        private StateType currentState;//当前计时状态
        private CatMood catMood;//小61当前的表情

        /// <summary>
        /// 当前的计时状态
        /// </summary>
        public StateType CurrentState
        {
            get { return currentState; }
            set
            {
                currentState = value;
                PropertyChange("CurrentState");
            }
        }

        /// <summary>
        /// 小61当前的表情
        /// </summary>
        public CatMood CatMood
        {
            get { return catMood; }
            set
            {
                catMood = value;
                PropertyChange("CatMood");
            }
        }

        public StateData()
        {
            currentState = StateType.None;
            catMood = CatMood.Idle;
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
