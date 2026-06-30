using System;

namespace Client.Core.Boosters
{
    public class BoostersManager
    {
        private static BoostersManager _instance;
        
        public static BoostersManager Instance => _instance ??= new BoostersManager();

        public event Action<CurrencyType> OnClickedBooster;

        public void ClickBooster(CurrencyType currencyType)
        {
            OnClickedBooster?.Invoke(currencyType);
        }
    }
}