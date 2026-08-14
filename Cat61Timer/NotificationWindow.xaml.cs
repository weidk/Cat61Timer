using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace Cat61Timer
{
    /// <summary>
    /// 时间到的通知弹窗（屏幕上方居中滑入 + 橙色闪动提示）
    /// 参考 Easy Cat Timer 的通知窗口：移动的是窗口本身
    /// </summary>
    public partial class NotificationWindow : Window
    {
        private DispatcherTimer autoCloseTimer;//自动关闭的定时器


        public NotificationWindow()
        {
            InitializeComponent();
        }


        #region 窗口的事件

        //当窗口加载完成时：定位到屏幕上方居中，然后滑入 + 闪动
        private void NotificationWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            //定位：水平居中，顶部留一点边距
            var workArea = SystemParameters.WorkArea;
            double targetTop = workArea.Top + 16;
            Left = (workArea.Right - Width) / 2;
            Top = targetTop - Height - 30;//先藏在屏幕外面
            Opacity = 0;

            /* 动画1：从屏幕上方滑进来 */
            DoubleAnimation slide = new DoubleAnimation(Top, targetTop, TimeSpan.FromMilliseconds(380))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            BeginAnimation(TopProperty, slide);

            /* 动画2：淡入 */
            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250));
            BeginAnimation(OpacityProperty, fadeIn);

            /* 动画3：橙色闪动（0→0.3→0，来回闪6次） */
            DoubleAnimation flash = new DoubleAnimation
            {
                From = 0,
                To = 0.32,
                Duration = TimeSpan.FromMilliseconds(280),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(6),
                BeginTime = TimeSpan.FromMilliseconds(420)
            };
            FlashBorder.BeginAnimation(OpacityProperty, flash);

            /* 10秒后自动关闭 */
            autoCloseTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(10)
            };
            autoCloseTimer.Tick += (s, args) => CloseNotification();
            autoCloseTimer.Start();
        }


        //点击弹窗：关闭弹窗，并打开主窗口
        private void Window_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            CloseNotification();
        }


        //点击[关闭]按钮
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseNotification();
        }
        #endregion


        #region 公开方法

        /// <summary>
        /// 关闭通知（滑出 + 淡出），并把主窗口带到前面
        /// </summary>
        public void CloseNotification()
        {
            if (autoCloseTimer != null) autoCloseTimer.Stop();

            //滑出去 + 淡出
            DoubleAnimation slide = new DoubleAnimation(Top, Top - Height - 30, TimeSpan.FromMilliseconds(260))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(240));
            BeginAnimation(TopProperty, slide);
            BeginAnimation(OpacityProperty, fadeOut);

            //动画结束后真正关闭
            DispatcherTimer closeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(280) };
            closeTimer.Tick += (s, args) =>
            {
                closeTimer.Stop();
                Close();
            };
            closeTimer.Start();

            //把主窗口带到前面
            if (AppManager.MainWindow != null)
            {
                if (AppManager.MainWindow.WindowState == WindowState.Minimized)
                {
                    AppManager.MainWindow.WindowState = WindowState.Normal;
                }
                AppManager.MainWindow.Activate();
            }
        }
        #endregion
    }
}
