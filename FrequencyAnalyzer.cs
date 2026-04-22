using System;
using System.Collections.Generic;
using System.Linq;

//Загрузка данных из COMTRADE(читает CFG и DAT;извлекает аналоговый канал напряжения;создаёт временную шкалу;возвращает массив мгновенных значений)

namespace Практическое_задание
{
    internal class FrequencyAnalyzer
    {
        private readonly double _nominalFrequency = 50.0;

        //Поиск нулевых переходов (снизу вверх) с интерполяцией
        private List<double> FindZeroCrossings(double[] signal, double samplingRate)
        {
            List<double> zeroTimes = new();

            for (int i = 1; i < signal.Length; i++)
            {
                double y1 = signal[i - 1];
                double y2 = signal[i];
                if (y1 < 0 && y2 >= 0)
                {
                    double t1 = (i - 1) / samplingRate;
                    double t2 = i / samplingRate;

                    double dy = y2 - y1;
                    if (Math.Abs(dy) < 1e-12)
                        continue;
                    double tZero = t1 - y1 * (t2 - t1) / dy;

                    zeroTimes.Add(tZero);
                }
            }

            return zeroTimes;
        }
        // Частота каждые 10 секунд (строго по ГОСТ)
        public List<double> Calculate10SecFrequencies(double[] signal, double samplingRate)
        {
            var zeroTimes = FindZeroCrossings(signal, samplingRate);
            List<double> frequencies = new();

            if (zeroTimes.Count < 2)
                return frequencies;

            double window = 10.0; 
            double maxTime = signal.Length / samplingRate;
            for (double tStart = 0; tStart + window <= maxTime; tStart += window)
            {
                double tEnd = tStart + window;

                // Находим ZC внутри окна
                var zc = zeroTimes.Where(z => z >= tStart && z <= tEnd).ToList();

                // Нужно минимум 2 перехода → минимум 1 период
                if (zc.Count < 2)
                {
                    frequencies.Add(double.NaN);
                    continue;
                }
                int N = zc.Count - 1;

                // Длительность N периодов
                double TN = zc.Last() - zc.First();

                if (TN <= 0)
                {
                    frequencies.Add(double.NaN);
                    continue;
                }
                double f = N / TN;

                frequencies.Add(f);
            }

            return frequencies;
        }
        // Отклонение частоты от 50 Гц
        public List<double> CalculateFrequencyDeviation(List<double> frequencies)
        {
            List<double> deviation = new();

            foreach (var f in frequencies)
            {
                if (double.IsNaN(f))
                    deviation.Add(double.NaN);
                else
                    deviation.Add(f - _nominalFrequency);
            }

            return deviation;
        }
    }
}
