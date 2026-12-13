using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// Enables us to spawn Towers on top of Tiles
// Inherits from IPointerEnterHandler and IPointerExitHandler in order to get mouse clicks
public class Tile : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Note that we hardcode a single tower
    public GameObject towerPrefab;
    public int towerCost;

    bool isTowerPlaced = false;
    bool isTileMousedOver = false;

    // OnPointerEnter comes from IPointerEnterHandler
    public void OnPointerEnter(PointerEventData eventData)
    {
        isTileMousedOver = true;
    }

    // OnPointerExit comes from IPointerExitHandler
    public void OnPointerExit(PointerEventData eventData)
    {
        isTileMousedOver = false;
    }


    // Update is called once per frame
    void Update()
    {
        // We check several things in order:
        // 1. Whether the mouse's left button is down (i.e. are we clicking this frame)
        // 2. If this tile is moused over
        // 3. Is there currently a tower on this tile
        // 4. Do we have enough currency
        // If all are yes, we spawn it
        if (Mouse.current.leftButton.wasPressedThisFrame && isTileMousedOver)
        {
            if (!isTowerPlaced && CurrencyManager.Instance.currency >= towerCost)
            {
                CurrencyManager.Instance.SpendCurrency(towerCost);
                SpawnTower();
            }
        }
    }

    void SpawnTower()
    {
        GameObject spawnedTower = Instantiate(towerPrefab, transform);
        spawnedTower.transform.localPosition = new Vector3(0, 0, 0);
        isTowerPlaced = true;
    }
}
