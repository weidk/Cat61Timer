namespace Cat61Timer
{
    /// <summary>
    /// 通知的系统：管理[时间到]的通知弹窗
    /// </summary>
    public class NotificationSystem
    {
        private NotificationWindow window;//当前的通知窗口（同一时间最多1个）


        /// <summary>
        /// 显示通知（如果已有一个通知，先关掉旧的）
        /// </summary>
        public void Show()
        {
            if (window != null)
            {
                try { window.Close(); } catch { }
                window = null;
            }

            window = new NotificationWindow();
            window.Show();
        }
    }
}
