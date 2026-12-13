using UnityEngine;
using UnityEngine.Events;

// Manages the game's currency (which comes from the Sun script)
public class CurrencyManager : MonoBehaviour
{
    public int currency = 0;

    // UnityEvents are a way to implement the observer pattern, to ensure CurrencyManager doesn't hold references to code it doesn't need to
    // https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/events/unityevent
    public UnityEvent<int> OnCurrencyChanged;
    
    // This implements the Singleton pattern, enabling any script in the game to access the CurrencyManager
    public static CurrencyManager Instance;

    // Awake comes before Start
    void Awake()
    {
        // To setup a Singleton, as soon as the object is created, if there is no Instance, set Instance to this
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("More than one CurrencyManager in the game");
        }
    }

    // AddCurrency can be called by any script through the single
    public void AddCurrency(int currencyToAdd)
    {
        currency += currencyToAdd;
        OnCurrencyChanged.Invoke(currency);
    }

    // SpendCurrency can be called by any script through the single
    public void SpendCurrency(int currencyToSpend)
    {
        if (currency >= currencyToSpend)
        {
            currency -= currencyToSpend;
            OnCurrencyChanged.Invoke(currency);
        }
    }
}
