using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // واجهة برمجية (Interface) تحدد وظائف أرشيف الأسعار
    public interface IRateService
    {
        SortedList<DateTime, DailyRates> Archive { get; }
        void LoadFromFolder(string folderPath);
        string ImportFile(string filePath);
        DailyRates GetLatestRates();
        List<DailyRates> GetRatesInRange(DateTime startDate, DateTime endDate);
    }

    public class JsonRateService : IRateService
    {
        // SortedList يرتب الأيام تلقائياً حسب التاريخ من الأقدم للأحدث
        public SortedList<DateTime, DailyRates> Archive { get; private set; }
            = new SortedList<DateTime, DailyRates>();

        private class JsonRateFileDto
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        public void LoadFromFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                return;

            string[] files = Directory.GetFiles(folderPath, "*.json");
            foreach (string file in files)
            {
                try
                {
                    ImportFile(file);
                }
                catch
                {
                    // تجاهل الملف غير الصالح عند التحميل التلقائي
                }
            }
        }

        public string ImportFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("ملف JSON غير موجود.", filePath);

            string json = File.ReadAllText(filePath);
            JavaScriptSerializer serializer = new JavaScriptSerializer
            {
                MaxJsonLength = int.MaxValue
            };

            JsonRateFileDto dto = serializer.Deserialize<JsonRateFileDto>(json);

            if (dto == null || string.IsNullOrWhiteSpace(dto.date) || dto.rates == null || dto.rates.Count == 0)
                throw new InvalidDataException("بنية ملف JSON غير صالحة.");

            DateTime parsedDate;
            if (!DateTime.TryParseExact(dto.date.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out parsedDate))
                throw new FormatException("صيغة التاريخ غير صحيحة (المطلوب yyyy-MM-dd).");

            if (!string.Equals(dto.@base?.Trim(), "USD", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("العملة المرجعية يجب أن تكون USD.");

            var normalizedRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in dto.rates)
            {
                if (string.IsNullOrWhiteSpace(item.Key))
                    continue;

                if (item.Value <= 0m)
                    throw new InvalidDataException($"سعر العملة {item.Key} يجب أن يكون موجباً.");

                normalizedRates[item.Key.Trim().ToUpperInvariant()] = item.Value;
            }

            if (!normalizedRates.TryGetValue("USD", out decimal usdRate) || usdRate != 1.0m)
                throw new InvalidDataException("يجب أن يحتوي الملف على USD بسعر 1.");

            parsedDate = parsedDate.Date;
            DailyRates daily = new DailyRates(parsedDate, "USD", normalizedRates);
            Archive[parsedDate] = daily; // يضيف أو يحدث اليوم
            return parsedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public DailyRates GetLatestRates()
        {
            if (Archive.Count == 0)
                return null;

            return Archive.Values[Archive.Count - 1];
        }

        public List<DailyRates> GetRatesInRange(DateTime startDate, DateTime endDate)
        {
            DateTime from = startDate.Date;
            DateTime to = endDate.Date;
            var result = new List<DailyRates>();

            foreach (var kvp in Archive)
            {
                if (kvp.Key >= from && kvp.Key <= to)
                    result.Add(kvp.Value);
            }

            return result;
        }
    }
}