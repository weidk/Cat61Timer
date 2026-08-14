using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Cat61Timer
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        #region 窗口的事件 -[初始化 / 关闭]

        //当窗口加载完成时
        private void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
        {
            //赋值
            AppManager.MainWindow = this;

            //初始化（数据绑定等）
            AppManager.Start();

            //恢复上次设置的时间（时：默认为上次填的数值）
            SettingData setting = AppManager.AppDatas.SettingData;
            HourTextBox.Text = setting.Hours.ToString("0");
            MinuteTextBox.Text = setting.Minutes.ToString("00");

            //恢复上次的窗口位置（要保证窗口在屏幕里面）
            if (!double.IsNaN(setting.WindowLeft) && !double.IsNaN(setting.WindowTop))
            {
                Left = KeepOnScreenX(setting.WindowLeft);
                Top = KeepOnScreenY(setting.WindowTop);
            }
            else
            {
                //第一次运行：屏幕右下角
                var workArea = SystemParameters.WorkArea;
                Left = workArea.Right - Width - 40;
                Top = workArea.Bottom - Height - 40;
            }
        }

        //当窗口正在关闭时：记住当前的时间设置
        private void MainWindow_OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            AppManager.AppDatas.SettingData.Hours = GetTextBoxNumber(HourTextBox, 9);
            AppManager.AppDatas.SettingData.Minutes = GetTextBoxNumber(MinuteTextBox, 59);
        }
        #endregion


        #region 窗口的事件 -[拖动 / 最小化 / 关闭]

        //拖动窗口
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        //最小化
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        //关闭
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        #endregion


        #region 窗口的事件 -[键盘]

        //按回车 = 开始计时
        private void MainWindow_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return &&
                AppManager.AppDatas.StateData.CurrentState == StateType.None)
            {
                StartTimer();
            }
        }
        #endregion


        #region 按钮的事件 -[开始 / 暂停 / 重置]

        //点击[开饭计时！]按钮
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartTimer();
        }

        //点击[暂停/继续]按钮
        private void PauseResumeButton_Click(object sender, RoutedEventArgs e)
        {
            if (AppManager.AppDatas.StateData.CurrentState == StateType.Pause)
            {
                AppManager.AppSystems.TimeSystem.Resume();
            }
            else
            {
                AppManager.AppSystems.TimeSystem.Pause();
            }
        }

        //点击[重置 / 再来一顿]按钮
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            //如果在倒计时中重置，小61会不开心（生气一下）
            if (AppManager.AppDatas.StateData.CurrentState == StateType.Run)
            {
                AppManager.AppSystems.CatSystem.PlayTempMood(CatMood.Angry);
            }

            AppManager.AppSystems.TimeSystem.Reset();
        }
        #endregion


        #region 按钮的事件 -[小时数 / 分钟数 的加减]

        private void HourUpButton_Click(object sender, RoutedEventArgs e)   { AddOrLessHour(1); }
        private void HourDownButton_Click(object sender, RoutedEventArgs e) { AddOrLessHour(-1); }
        private void MinuteUpButton_Click(object sender, RoutedEventArgs e)   { AddOrLessMinute(1); }
        private void MinuteDownButton_Click(object sender, RoutedEventArgs e) { AddOrLessMinute(-1); }


        /// <summary>
        /// 加或者减 小时数（0-9 循环，只有一位数）
        /// </summary>
        private void AddOrLessHour(int change)
        {
            int hour = GetTextBoxNumber(HourTextBox, 9);
            hour += change;

            if (hour < 0) hour = 9;
            if (hour > 9) hour = 0;

            HourTextBox.Text = hour.ToString("0");
        }

        /// <summary>
        /// 加或者减 分钟数（0-59 循环）
        /// </summary>
        private void AddOrLessMinute(int change)
        {
            int minute = GetTextBoxNumber(MinuteTextBox, 59);
            minute += change;

            if (minute < 0) minute = 59;
            if (minute > 59) minute = 0;

            MinuteTextBox.Text = minute.ToString("00");
        }
        #endregion


        #region 文本框的事件 -[只允许输入数字 / 滚轮调节 / 失焦修正]

        //只允许输入数字
        private void TimeTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        //禁用粘贴、空格
        private void TimeTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl ||
                e.Key == Key.Space || e.Key == Key.ImeProcessed)
            {
                e.Handled = true;
            }
        }

        //失去焦点时：修正格式（补零、限制范围）
        private void TimeTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == HourTextBox)
            {
                HourTextBox.Text = GetTextBoxNumber(HourTextBox, 9).ToString("0");
            }
            else if (textBox == MinuteTextBox)
            {
                MinuteTextBox.Text = GetTextBoxNumber(MinuteTextBox, 59).ToString("00");
            }
        }

        //鼠标滚轮调节小时数
        private void HourTextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            AddOrLessHour(e.Delta / 120);
            e.Handled = true;
        }

        //鼠标滚轮调节分钟数
        private void MinuteTextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            AddOrLessMinute(e.Delta / 120);
            e.Handled = true;
        }
        #endregion


        #region 猫咪的事件 -[摸摸小61]

        //点击小61
        private void CatGrid_OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            switch (AppManager.AppDatas.StateData.CurrentState)
            {
                case StateType.Run:
                case StateType.Pause:
                    //倒计时中点它：小61生气（但不会打断计时）
                    AppManager.AppSystems.CatSystem.PlayTempMood(CatMood.Angry);
                    break;

                case StateType.Finished:
                    //吃完了点它：开心地玩耍
                    AppManager.AppSystems.CatSystem.PlayTempMood(CatMood.Play);
                    break;

                default:
                    //空闲时点它：随机玩耍或洗脸
                    CatMood mood = (Tools.GetRandom(0, 2) == 0) ? CatMood.Play : CatMood.Wash;
                    AppManager.AppSystems.CatSystem.PlayTempMood(mood);
                    break;
            }
        }
        #endregion


        #region 私有方法

        /// <summary>
        /// 开始计时
        /// </summary>
        private void StartTimer()
        {
            int hour = GetTextBoxNumber(HourTextBox, 9);
            int minute = GetTextBoxNumber(MinuteTextBox, 59);
            int totalSeconds = hour * 3600 + minute * 60;

            //没有设时间就想开始？小61会生气抗议的！
            if (totalSeconds <= 0)
            {
                AppManager.AppSystems.CatSystem.PlayTempMood(CatMood.Angry);
                return;
            }

            AppManager.AppSystems.TimeSystem.Start(totalSeconds);
        }

        /// <summary>
        /// 读取文本框里的数字（安全的转换）
        /// </summary>
        private int GetTextBoxNumber(TextBox textBox, int max)
        {
            int number;
            if (!int.TryParse(textBox.Text, out number)) number = 0;
            return Tools.Clamp(number, 0, max);
        }

        /// <summary>
        /// 保证窗口的X坐标在屏幕内
        /// </summary>
        private double KeepOnScreenX(double x)
        {
            var virtualScreen = new
            {
                Left = SystemParameters.VirtualScreenLeft,
                Right = SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth
            };
            if (x < virtualScreen.Left) return virtualScreen.Left;
            if (x > virtualScreen.Right - Width) return virtualScreen.Right - Width;
            return x;
        }

        /// <summary>
        /// 保证窗口的Y坐标在屏幕内
        /// </summary>
        private double KeepOnScreenY(double y)
        {
            var virtualScreen = new
            {
                Top = SystemParameters.VirtualScreenTop,
                Bottom = SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight
            };
            if (y < virtualScreen.Top) return virtualScreen.Top;
            if (y > virtualScreen.Bottom - Height) return virtualScreen.Bottom - Height;
            return y;
        }
        #endregion
    }
}
