namespace Cat61Timer
{
    /// <summary>
    /// 应用的数据（聚合所有数据类）
    /// </summary>
    public class AppDatas
    {
        private readonly TimeData timeData;
        private readonly SettingData settingData;
        private readonly StateData stateData;

        public TimeData TimeData { get { return timeData; } }
        public SettingData SettingData { get { return settingData; } }
        public StateData StateData { get { return stateData; } }

        public AppDatas()
        {
            timeData = new TimeData();
            settingData = new SettingData();
            stateData = new StateData();
        }
    }

    /// <summary>
    /// 所有的子系统（聚合类）
    /// </summary>
    public class AppSystems
    {
        private readonly TimeSystem timeSystem;
        private readonly CatSystem catSystem;
        private readonly SaveSystem saveSystem;
        private readonly NotificationSystem notificationSystem;

        public TimeSystem TimeSystem { get { return timeSystem; } }
        public CatSystem CatSystem { get { return catSystem; } }
        public SaveSystem SaveSystem { get { return saveSystem; } }
        public NotificationSystem NotificationSystem { get { return notificationSystem; } }

        public AppSystems()
        {
            timeSystem = new TimeSystem();
            catSystem = new CatSystem();
            saveSystem = new SaveSystem();
            notificationSystem = new NotificationSystem();
        }
    }
}
