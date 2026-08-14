using System;

namespace Cat61Timer
{
    /// <summary>
    /// 工具类
    /// </summary>
    public static class Tools
    {
        /// <summary>
        /// 把数值限制在某个范围内
        /// </summary>
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>
        /// 获取一个随机数（最小值 <= 返回值 < 最大值）
        /// </summary>
        public static int GetRandom(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }
    }
}
