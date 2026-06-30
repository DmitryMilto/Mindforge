namespace Client
{
    public enum CurrencyType
    {
        // Currency
        Life = 0,
        Star = 1,
        Crystals = 2,
        
        // Boosters
        HalfAnswers = 20,
        PeopleVoice = 21,
    }

    public enum Scene
    {
        Initialize,
        Main
    }

    public enum GiftPopUpType
    {
        FreeGems,
        SpecialGift
    }
    
    public enum LevelProgressState : byte
    {
        None,
        Unlocked,
        Opened,
        Started,
        Completed
    }

    public enum GameMode
    {
        None,
        Classic,
        Event
    }
}