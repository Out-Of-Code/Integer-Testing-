using UnityEngine;

[RequireComponent(typeof(InteractPrompt))]
public class WorldPickup : MonoBehaviour
{
    public enum PickupKind
    {
        Item,
        Program
    }

    public PickupKind kind = PickupKind.Item;
    public InventoryItemDefinition item;
    public ProgramDefinition program;

    InteractPrompt prompt;

    void Awake()
    {
        prompt = GetComponent<InteractPrompt>();
        prompt.onInteract.AddListener(TryCollect);
    }

    public void TryCollect()
    {
        InventorySystem inventory = FindFirstObjectByType<InventorySystem>();
        if (inventory == null)
        {
            Debug.LogWarning("Cannot collect pickup: no InventorySystem exists in the scene.");
            return;
        }

        bool collected = false;

        if (kind == PickupKind.Item)
            collected = inventory.AddItem(item);
        else
            collected = inventory.InstallProgram(program);

        if (collected)
            Destroy(gameObject);
        else
            Debug.Log("Pickup rejected: inventory full, program already installed, or insufficient wristband storage.");
    }
}
