using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    // يطبق التغليف (Encapsulation) لحفظ بيانات يوم واحد من الأسعار
    public class DailyRates
    {
        public DateTime Date { get; private set; }
        public string BaseCurrency { get; private set; }
        public Dictionary<string, decimal> Rates { get; private set; }

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
                throw new ArgumentException("العملة المرجعية مطلوبة.", nameof(baseCurrency));

            if (rates == null || rates.Count == 0)
                throw new ArgumentException("قاموس الأسعار فارغ أو غير صالح.", nameof(rates));

            Date = date.Date;
            BaseCurrency = baseCurrency.Trim().ToUpperInvariant();
            Rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var kvp in rates)
            {
                if (string.IsNullOrWhiteSpace(kvp.Key))
                    continue;

                if (kvp.Value <= 0m)
                    throw new ArgumentOutOfRangeException(nameof(rates), $"سعر العملة {kvp.Key} يجب أن يكون موجباً.");

                Rates[kvp.Key.Trim().ToUpperInvariant()] = kvp.Value;
            }

            if (Rates.Count == 0)
                throw new ArgumentException("لا توجد أسعار صالحة في الملف.", nameof(rates));
        }

        public bool TryGetRate(string currencyCode, out decimal rate)
        {
            rate = 0m;
            if (string.IsNullOrWhiteSpace(currencyCode))
                return false;

            return Rates.TryGetValue(currencyCode.Trim().ToUpperInvariant(), out rate);
        }

        // دالة مساعدة ترجع اسم العملة بالعربية
        public static string GetArabicName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return string.Empty;

            switch (code.Trim().ToUpperInvariant())
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code.Trim().ToUpperInvariant();
            }
        }
    }
}