using System;

//Предварительная обработка сигнала (требование ГОСТ 30804.4.30) (FIR-фильтр;удаление DC-смещения)

namespace Практическое_задание
{
    internal class Preprocessor
    {
        private const int _firWindow = 4;

        // Удаление DC-смещения
        public double[] RemoveDC(double[] x)
        {
            if (x == null || x.Length == 0)
                throw new ArgumentException("Сигнал пустой");

            double mean = 0;
            for (int i = 0; i < x.Length; i++)
                mean += x[i];

            mean /= x.Length;

            double[] y = new double[x.Length];
            for (int i = 0; i < x.Length; i++)
                y[i] = x[i] - mean;

            return y;
        }

        // FIR-фильтр 
        public double[] ApplyFIR(double[] x)
        {
            if (x == null || x.Length == 0)
                throw new ArgumentException("Сигнал пустой");

            double[] y = new double[x.Length];
            double sum = 0;

            for (int i = 0; i < x.Length; i++)
            {
                sum += x[i];

                if (i >= _firWindow)
                    sum -= x[i - _firWindow];

                int count = Math.Min(i + 1, _firWindow);
                y[i] = sum / count;
            }

            return y;
        }

        // Полная обработка сигнала
        public double[] Process(double[] x)
        {
            var noDC = RemoveDC(x);
            var filtered = ApplyFIR(noDC);
            return filtered;
        }
    }
}
