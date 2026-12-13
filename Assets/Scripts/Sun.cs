using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// The Sun script is a clickable object that grants currency
// Inherits from IPointerEnterHandler and IPointerExitHandler in order to get mouse clicks
public class Sun : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int currencyToAdd;
    // THis tracks the current status of the mouse
    bool isSunMousedOver = false;

    // OnPointerEnter comes from IPointerEnterHandler
    public void OnPointerEnter(PointerEventData eventData)
    {
        isSunMousedOver = true;
    }

    // OnPointerExit comes from IPointerExitHandler
    public void OnPointerExit(PointerEventData eventData)
    {
        isSunMousedOver = false;
    }

    void Update()
    {
        // Mouse.current.leftButton.wasPressedThisFrame checks whether the mouse started being clicked this frame
        if (Mouse.current.leftButton.wasPressedThisFrame && isSunMousedOver)
        {
            // Uses the Singleton aspect of CurrencyManager to call AddCurrency
            CurrencyManager.Instance.AddCurrency(currencyToAdd);
            Destroy(gameObject);
        }
    }
}
