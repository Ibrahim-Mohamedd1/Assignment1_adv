using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_adv
{
    internal class Range<T> where T : IComparable
    {
        public T Min { get; }
        public T Max { get; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                Console.WriteLine("Worng Input");

            Min = min;
            Max = max;
        }
        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }
        public double Length()
        {
            try
            {
                dynamic minValue = Min;
                dynamic maxValue = Max;
                return (double)(maxValue - minValue);
            }
            catch
            {
                throw new Exception("Wrong Input");
            }
        }
    }
}
