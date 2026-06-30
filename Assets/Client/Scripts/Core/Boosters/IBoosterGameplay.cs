using System;
using Client;

namespace Client.Core.Boosters
{
    public interface IBoosterGameplay
    {
        public event Action<CurrencyType> OnBoosterStartUsed;
        public event Action<CurrencyType> OnBoosterCompleted;
        public abstract bool CanUse(CurrencyType boosterCurrencyType);
        public abstract void UseBooster(CurrencyType boosterCurrencyType);
    }
}

namespace TriviaSpin
{
    

    public interface IBoosterGameplay
    {
        public Action<CurrencyType> OnBoosterStartUsed { get; set; }
        public Action<CurrencyType> OnBoosterCompleted  { get; set; }
        public abstract bool CanUse(CurrencyType boosterCurrencyType);
        public abstract void UseBooster(CurrencyType boosterCurrencyType);
    }
}
