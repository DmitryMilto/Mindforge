using System.Globalization;
using Severex.Localizations;

namespace Tools.Extensions
{
    public static class CurrencyExtensions
    {
        public static string ToCurrencyString(this int currencyCount)
        {
            return currencyCount > 999 
                ? currencyCount.ToString(GetValidFormat(currencyCount), CultureInfo.InvariantCulture) 
                : currencyCount.ToString();
        }
        
        public static string ToCurrencyString(this int currencyCount, string format)
        {
            return string.Format(format, ToCurrencyString(currencyCount));
        }
        
        public static string ToKString(this int currencyCount)
        {
            return currencyCount <= 9999 ? currencyCount.ToCurrencyString() : currencyCount/1000 + "K";
        }

        private static string GetValidFormat(int number)
        {
            return number <= 999999 
                ? LocalizationManager.TranslateKey("currency_format_less")
                : LocalizationManager.TranslateKey("currency_format_more");
        }
    }
}