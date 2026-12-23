using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalDatabase", menuName = "Integer/Global Database")]
public class GlobalDatabase : ScriptableObject
{
    public List<LevelDatabase> levelDatabases = new();
    public List<GameObject> uniqueRooms = new();
    public List<GameObject> uniqueFurniture = new();
    public List<GameObject> uniqueItems = new();
    public List<GameObject> uniquePrefabs = new();
}
