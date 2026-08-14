using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Cat61Timer
{
    /// <summary>
    /// 枚举 → Visibility
    /// 用法：Binding 枚举属性，ConverterParameter=枚举名。
    /// 值相等 → Visible，不相等 → Collapsed
    /// </summary>
    public class EnumToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string enumName = parameter as string;
            if (value == null || enumName == null) return Visibility.Collapsed;

            return value.ToString() == enumName ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// 枚举 → bool（用于按钮的IsEnabled等）
    /// 值相等 → true
    /// </summary>
    public class EnumEqualsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string enumName = parameter as string;
            if (value == null || enumName == null) return false;

            return value.ToString() == enumName;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// 状态 → 暂停按钮的文字
    /// Run → 「暂停」，Pause → 「继续」
    /// </summary>
    public class PauseButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is StateType && (StateType)value == StateType.Pause) return "继续";
            return "暂停";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
