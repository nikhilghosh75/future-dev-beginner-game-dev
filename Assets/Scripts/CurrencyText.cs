using TMPro;
using UnityEngine;

// The UI element that controls the Currency Text
// It subscribes to the CurrencyManager UnityEvent and only responds to it
public class CurrencyText : MonoBehaviour
{
    public TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // The AddListener functions subscribes to the Event
        CurrencyManager.Instance.OnCurrencyChanged.AddListener(OnCurrencyChanged);
        text.text = CurrencyManager.Instance.currency.ToString();
    }

    void OnCurrencyChanged(int currency)
    {
        text.text = currency.ToString();
    }
}
