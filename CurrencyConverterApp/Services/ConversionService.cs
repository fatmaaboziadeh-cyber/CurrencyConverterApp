using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    public class ConversionService
    {
        // قائمة المفضلة المؤقتة في الذاكرة (من عملة، إلى عملة) باستخدام Tuple و List
        public List<Tuple<string, string>> Favorites { get; private set; }
            = new List<Tuple<string, string>>();

        public decimal ConvertAmount(decimal amount, decimal rateFrom, decimal rateTo)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ يجب أن يكون قيمة غير سالبة.");
            if (rateFrom <= 0m || rateTo <= 0m)
                throw new ArgumentOutOfRangeException("أسعار الصرف يجب أن تكون موجبة.");

            return amount * (rateTo / rateFrom);
        }

        public decimal GetUnitRate(decimal rateFrom, decimal rateTo)
        {
            if (rateFrom <= 0m || rateTo <= 0m)
                throw new ArgumentOutOfRangeException("أسعار الصرف يجب أن تكون موجبة.");

            return rateTo / rateFrom;
        }

        public bool AddFavorite(string fromCurrency, string toCurrency, out string message)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                message = "يرجى اختيار العملتين أولاً.";
                return false;
            }

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            foreach (var pair in Favorites)
            {
                if (string.Equals(pair.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(pair.Item2, to, StringComparison.OrdinalIgnoreCase))
                {
                    message = "هذا الزوج موجود مسبقاً في قائمة المفضلة.";
                    return false;
                }
            }

            Favorites.Add(Tuple.Create(from, to));
            message = "تمت إضافة زوج العملات إلى المفضلة.";
            return true;
        }

        public bool RemoveFavoriteAt(int index)
        {
            if (index < 0 || index >= Favorites.Count)
                return false;

            Favorites.RemoveAt(index);
            return true;
        }

        public void ClearFavorites()
        {
            Favorites.Clear();
        }
    }
}