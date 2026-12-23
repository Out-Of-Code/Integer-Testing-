using UnityEngine;

[System.Flags]
public enum ItemType
{
    None = 0,
    Filler = 1 << 0,
    Collectible = 1 << 1,
    KeyItem = 1 << 2,
    Equipment = 1 << 3
}

public class SpawnableItem : MonoBehaviour
{
    public ItemType type = ItemType.Filler;
}

[System.Serializable]
public class WeightedItem
{
    public GameObject prefab;

    [Min(1)]
    public int weight = 1;

    public ItemType type = ItemType.Filler;
}

public class ItemSpawn : MonoBehaviour
{
    [Tooltip("The spawn point can choose any item matching at least one selected flag.")]
    public ItemType allowedTypes = (ItemType)(-1);

    [Range(0f, 1f)]
    public float spawnChance = 1f;

    public bool required;

    [HideInInspector]
    public bool occupied;
}
