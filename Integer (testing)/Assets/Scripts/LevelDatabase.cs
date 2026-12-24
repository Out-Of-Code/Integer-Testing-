using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Integer/Level Database")]
public class LevelDatabase : ScriptableObject
{
    [Header("Rooms")]
    public WeightedRoom[] rooms;
    public WeightedRoom[] sideRooms;

    [Header("Furniture")]
    public WeightedFurniture[] furniture;

    [Header("Items")]
    public WeightedItem[] items;
}
