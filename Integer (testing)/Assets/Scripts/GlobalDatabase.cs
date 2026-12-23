using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalDatabase", menuName = "Integer/Global Database")]
public class GlobalDatabase : ScriptableObject
{
    [HideInInspector] public List<LevelDatabase> levelDatabases = new();
    [HideInInspector] public List<GameObject> uniquePrefabs = new();
}
