using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private string itemId;
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private bool respawnable;

    private bool playerInside;
    private bool opened;

    void Start()
    {
        SaveManager.OnSaveDataLoaded += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        SaveManager.OnSaveDataLoaded -= Refresh;
    }

    void Refresh()
    {
        opened = !respawnable && WorldState.Instance != null && WorldState.Instance.HasItem(itemId);
        gameObject.SetActive(respawnable || !opened);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }

    void Update()
    {
        if (!playerInside || opened) return;
        if (WorldState.Instance == null || !Input.GetKeyDown(interactKey)) return;

        WorldState.Instance.AddItem(itemId);
        opened = !respawnable;
        Debug.Log($"Obtained item: {itemId}");
        Debug.Log($"Number of {itemId}: {WorldState.Instance.GetCount(itemId)}");

        if (opened)
            gameObject.SetActive(false);
    }
}
