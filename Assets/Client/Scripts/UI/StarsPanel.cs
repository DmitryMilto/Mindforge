using Client;
using Tools.Extensions;
using UI;
using VContainer;

public class StarsPanel : CurrencyItemPanel
{
    [Inject] public  ShopContainer _shopContainer;

    public override CurrencyType CurrencyType => CurrencyType.Star;
    
    protected override void Start()
    {
        _shopContainer.AddObserver(this);
        base.Start();
        UpdateView(CurrencyType);
    }

    public void SetValue(int value)
    {
        _text.text = value.ToKString();
    }

    public override void UpdateView(CurrencyType type)
    {
        SetValue(_shopContainer.GetCurrencyCount(CurrencyType, true));
    }
}