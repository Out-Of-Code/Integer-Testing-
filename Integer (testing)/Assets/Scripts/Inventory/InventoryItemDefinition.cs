using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Integer/Inventory/Item")]
public class InventoryItemDefinition : ScriptableObject
{
    [Header("Identity")]
    public string itemName = "New Item";
    [TextArea] public string description;

    [Header("World")]
    [Tooltip("Prefab used when this item is dropped into the world.")]
    public GameObject worldPickupPrefab;

    [Header("Classification")]
    public ItemType type = ItemType.Filler;
}
