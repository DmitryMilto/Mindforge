using System;
using System.Collections;
using System.Linq;
using Client;
using Client.RemoteConfig;
using Severex.RemoteConfig;
using Severex.Tools;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class ShopContainer : AObservable<CurrencyType>,IInitializable
{
    [Inject] public  AppData _appData;
    
    public static ShopContainer Instance { get; private set; }
    
    public event Action<CurrencyType, int> OnCurrencyUsed;
    public event Action<CurrencyType, int> OnCurrencyAdded;

    public void Initialize()
    {
        CoroutineManager.StartCoroutineStatic(InitializeCoroutine());
        Instance = this;
    }

    private IEnumerator InitializeCoroutine()
    {
        yield return null;

#if !NO_FIREBASE

        if (!RemoteConfigManager<RemoteKey>.SettedDefaultValues)
        {
            RemoteConfigManager<RemoteKey>.OnSetDefaultValues += OnSaveDefaultConfig;
        }
        else
        {
            OnSaveDefaultConfig();
        }
#endif

        _appData.Lives.OnVisibleChanged += value => UpdateObservers(CurrencyType.Life);
        _appData.Cristals.OnVisibleChanged += value => UpdateObservers(CurrencyType.Crystals);
        _appData.Stars.OnVisibleChanged += value => UpdateObservers(CurrencyType.Star);
    }

    private void OnSaveDefaultConfig(bool sucsess = true)
    {
        if (!RemoteConfigManager<RemoteKey>.IsInitialized) return;

        foreach (var currencyType in Enum.GetValues(typeof(CurrencyType)).Cast<CurrencyType>())
        {
            UpdateObservers(currencyType);
        }
    }

    private int GetPrefs(CurrencyType currencyType)
    {
        switch (currencyType)
        {
            case CurrencyType.Life:
                return _appData.Lives.GetValue();
            case CurrencyType.Star:
                return _appData.Stars.GetValue();
            case CurrencyType.Crystals:
                return _appData.Cristals.GetValue();
            default:
                DDebug.LogError($"[Shop] Not exists currency type: {currencyType}");
                return 0;
        }
    }
    
    private int GetVisiblePrefs(CurrencyType currencyType)
    {
        switch (currencyType)
        {
            case CurrencyType.Life:
                return _appData.Lives.GetVisibleValue();
            case CurrencyType.Star:
                return _appData.Stars.GetVisibleValue();
            case CurrencyType.Crystals:
                return _appData.Cristals.GetVisibleValue();
            default:
                DDebug.LogError($"[Shop] Not exists currency type: {currencyType}");
                return 0;
        }
    }

    private void SetPrefs(CurrencyType currencyType, int value, bool updateVisible = true)
    {
        switch (currencyType)
        {
            case CurrencyType.Life:
                _appData.Lives.Set(value, updateVisible);
                break;
            case CurrencyType.Star:
                _appData.Stars.Set(value, updateVisible);
                break;
            case CurrencyType.Crystals:
                _appData.Cristals.Set(value, updateVisible);
                break;
            default:
                DDebug.LogError($"[Shop] Not exists currency type: {currencyType}");
                break;
        }

        if (updateVisible) UpdateObservers(currencyType);
        
        PlayerPrefs.Save();
    }

    public void UpdateVisible(CurrencyType currencyType)
    {
        switch (currencyType)
        {
            case CurrencyType.Life:
                _appData.Lives.UpdateVisible();
                break;
            case CurrencyType.Star:
                _appData.Stars.UpdateVisible();
                break;
            case CurrencyType.Crystals:
                _appData.Cristals.UpdateVisible();
                break;
            
            default:
                DDebug.LogError($"[Shop] Not exists currency type: {currencyType}");
                break;
        }
    }

    public int GetCurrencyCount(CurrencyType currencyType, bool isVisible = false)
    {
        return isVisible ? GetVisiblePrefs(currencyType) : GetPrefs(currencyType);
    }

    public void AddCurrencyCount(CurrencyType currencyType, int count, bool updateVisible = true)
    {
        var was = GetPrefs(currencyType);
        SetPrefs(currencyType, was + count, updateVisible);

        OnCurrencyAdded?.Invoke(currencyType, was + count);
    }

    public bool CanUseCurrencyCount(CurrencyType currencyType, int count = 1)
    {
        var countLeft = GetPrefs(currencyType);
        return countLeft >= count;
    }

    public bool UseCurrencyCount(CurrencyType currencyType, int count = 1)
    {
        var countLeft = GetPrefs(currencyType);
        if (countLeft >= count)
        {
            SetPrefs(currencyType, countLeft - count);
            OnCurrencyUsed?.Invoke(currencyType, countLeft - count);
            return true;
        }

        return false;
    }
}