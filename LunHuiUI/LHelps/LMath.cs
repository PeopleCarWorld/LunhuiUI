using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunHuiUI.LHelps
{
    public static class LMath
    {
        /// <summary>数值限定在min‑max之间，替代Math.Clamp（兼容.NET Framework4.7.2）</summary>
        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>float版本数值限定，替代Math.Clamp</summary>
        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        /// <summary>double版本数值限定，替代Math.Clamp</summary>
        public static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }

}
