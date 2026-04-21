using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wisp.Comtrade;
using Wisp.Comtrade.Models;

//Загрузка данных из COMTRADE(читает CFG и DAT;извлекает аналоговый канал напряжения;создаёт временную шкалу;возвращает массив мгновенных значений)

namespace Практическое_задание
{
    internal class ComtradeLoader
    {
        private ConfigurationHandler _cfg;
        private RecordReader _reader;

        private int _voltageChannelIndex = -1;

        public double SamplingRate { get; private set; }
        public DateTime StartTime { get; private set; }

        public void Load(string cfgPath)
        {
            // Загружаем конфигурацию
            _cfg = new ConfigurationHandler(cfgPath);

            // Загружаем данные
            _reader = new RecordReader(cfgPath);

            SamplingRate = _cfg.SampleRates[0].SamplingFrequency;
            StartTime = _cfg.StartTime;

            FindVoltageChannel();
        }

        // Возвращает массив мгновенных значений напряжения
        public double[] GetSignal()
        {
            if (_voltageChannelIndex < 0)
                throw new Exception("Канал напряжения не найден.");

            return _reader.GetAnalogPrimaryChannel(_voltageChannelIndex).ToArray();
        }

        // Возвращает временную шкалу (DateTime для каждого отсчёта)
        public List<DateTime> GetTimeStamps()
        {
            if (_voltageChannelIndex < 0)
                throw new Exception("Канал напряжения не найден.");

            int count = _reader.GetAnalogPrimaryChannel(_voltageChannelIndex).Count;
            double dt = 1.0 / SamplingRate;

            var timestamps = new List<DateTime>(count);

            for (int i = 0; i < count; i++)
                timestamps.Add(StartTime.AddSeconds(i * dt));

            return timestamps;
        }

        // Поиск фазного канала напряжения (UA, VA, A, Phase A)
        private void FindVoltageChannel()
        {
            var regexA = new System.Text.RegularExpressions.Regex(
                @"(UA|VA|U[_\s]*A|V[_\s]*A|PHASE[\s_]*A)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            for (int i = 0; i < _cfg.AnalogChannelsCount; i++)
            {
                var ch = _cfg.AnalogChannelInformationList[i];

                bool isVoltage =
                    ch.Units.ToLower().Contains("v") ||
                    ch.Units.ToLower().Contains("в");

                if (!isVoltage)
                    continue;

                if (regexA.IsMatch(ch.Name))
                {
                    _voltageChannelIndex = i;
                    return;
                }
            }

            throw new Exception("Не удалось определить фазный канал напряжения A.");
        }
    }
}