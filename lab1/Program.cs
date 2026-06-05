using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class TimeInterval
    {
        private readonly int _totalSeconds;

        public int Hours => _totalSeconds / 3600;
        public int Minutes => (_totalSeconds % 3600) / 60;
        public int Seconds => _totalSeconds % 60;

        public TimeInterval(int h, int m, int s)
        {
            _totalSeconds = 3600 * h + 60 * m + s;

            if (_totalSeconds < 0)
            {
                throw new ArgumentOutOfRangeException("Время не может быть отрицательным");
            }
        }

        private TimeInterval(int totalSeconds) => _totalSeconds = totalSeconds;


        public override string ToString() => $"{_totalSeconds / 3600:D2}:{_totalSeconds % 3600 / 60:D2}:{_totalSeconds % 60:D2}";


        public static TimeInterval operator +(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            return new TimeInterval(a._totalSeconds + b._totalSeconds);
        }

        public static TimeInterval operator -(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            if (a._totalSeconds - b._totalSeconds < 0) {
                return new TimeInterval(0);
            }
            else
            {
                return new TimeInterval(a._totalSeconds - b._totalSeconds);
            }

        }

        public static TimeInterval operator *(TimeInterval a, int b)
        {
            if (a is null) throw new ArgumentNullException("Аргумент не может быть null");
            if (b < 0) throw new ArgumentException("Множитель не может быть меньше нуля");
            return new TimeInterval(a._totalSeconds * b);
        }

        public static TimeInterval operator /(TimeInterval a, int b)
        {
            if (a is null) throw new ArgumentNullException("Аргумент не может быть null");
            if (b == 0) throw new DivideByZeroException("На ноль делить нельзя");
            return new TimeInterval(a._totalSeconds / b);
        }


        public static bool operator ==(TimeInterval a, TimeInterval b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a._totalSeconds == b._totalSeconds;
        }

        public static bool operator !=(TimeInterval a, TimeInterval b)
        {
            return !(a == b);
        }

        public static bool operator >(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            return (a._totalSeconds > b._totalSeconds);
        }

        public static bool operator <(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            return (a._totalSeconds < b._totalSeconds);
        }

        public static bool operator >=(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            return (a._totalSeconds >= b._totalSeconds);
        }

        public static bool operator <=(TimeInterval a, TimeInterval b)
        {
            if (a is null || b is null) throw new ArgumentNullException("Аргументы не могут быть null");
            return (a._totalSeconds <= b._totalSeconds);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            TimeInterval t1 = new TimeInterval(0, 5, 60);
            TimeInterval t2 = new TimeInterval(0, 7, 0);
            Console.WriteLine($"Интервал 1: {t1}");
            Console.WriteLine($"Интервал 2: {t2}");

            TimeInterval t3 = t1 + t2;
            TimeInterval t4 = t1 - t2;
            TimeInterval t5 = t1 * 2;
            TimeInterval t6 = t1 / 2;

            bool eq = t1 == t2;
            bool neq = t1 != t2;
            bool more = t1 > t2;
            bool less = t1 < t2;
            bool meq = t1 >= t2;
            bool leq = t1 <= t2;



            Console.WriteLine($"Сумма: {t3}");
            Console.WriteLine($"Разность: {t4}");
            Console.WriteLine($"Умножение: {t5}");
            Console.WriteLine($"Деление: {t6}\n\n");

            Console.WriteLine($"Оператор ==: {eq}");
            Console.WriteLine($"Оператор !=: {neq}");
            Console.WriteLine($"Оператор >: {more}");
            Console.WriteLine($"Оператор <: {less}");
            Console.WriteLine($"Оператор >=: {meq}");
            Console.WriteLine($"Оператор <=: {leq}");
        }
    }
}
