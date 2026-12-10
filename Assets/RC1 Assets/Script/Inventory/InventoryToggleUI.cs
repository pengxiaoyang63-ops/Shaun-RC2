using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class InventoryToggleUI : MonoBehaviour
{
    [SerializeField] private Key toggleKey = Key.E;

    private bool isOpen;
    private float timeScaleBeforeOpen = 1f;

    void Start()
    {
        SetOpen(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current[toggleKey].wasPressedThisFrame)
            SetOpen(!isOpen);
        
        //Refresh();
    }

    public void SetOpen(bool open)
    {
        isOpen = open;

        for (int i = 0; i < transform.childCount; i++)
            transform.GetChild(i).gameObject.SetActive(open);

        if (open) Refresh();

    }

    public void Refresh()
    {
        
        Transform slots = GameObject.Find("InventoryUI/Inventory1/Slots").transform;
        Transform items = GameObject.Find("obtainableInventoryItems").transform;

        int i = 0;

        foreach (Transform slot in slots)
        {
            Image img = slot.Find("Icon").GetComponent<Image>();
            img.preserveAspect = true;
            img.enabled = false;
            img.sprite = null;

            if (i < items.childCount)
            {
                Transform item = items.GetChild(i);
                SpriteRenderer sr = item.GetComponent<SpriteRenderer>();
                Collectitem collect = item.GetComponent<Collectitem>();

                if (sr != null && collect != null && WorldState.Instance.HasItem(collect.itemId))
                {
                    img.sprite = sr.sprite;
                    img.color = sr.color;
                    img.enabled = sr.sprite != null;
                }
            }
            i++;
        }
    }


}
 