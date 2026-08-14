namespace Cat61Timer
{
    /// <summary>
    /// 计时器的状态
    /// </summary>
    public enum StateType : byte
    {
        None,     //空闲（设置时间的界面）
        Run,      //倒计时中
        Pause,    //暂停中
        Finished  //完成了（开饭！）
    }

    /// <summary>
    /// 小61的表情/动作（对应 Assets 里的图片）
    /// </summary>
    public enum CatMood : byte
    {
        None,
        Idle,    //闲趴
        Hungry,  //奔向罐罐（倒计时中：等待开饭）
        Sleep,   //打盹（暂停中）
        Eat,     //开饭！（完成了）
        Angry,   //生气（没设时间就想开始 / 计时被强制打断）
        Play,    //玩耍
        Wash     //洗脸
    }
}
