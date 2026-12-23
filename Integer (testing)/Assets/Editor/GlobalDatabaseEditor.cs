using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "GlobalDatabase", menuName = "Integer/Global Database")]
public class GlobalDatabase : ScriptableObject
{
    [HideInInspector] public List<GameObject> uniquePrefabs = new();
    [HideInInspector] public List<LevelDatabase> levelDatabases = new();
}

[CustomEditor(typeof(GlobalDatabase))]
public class GlobalDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(8);

        if (GUILayout.Button("Rebuild Global Catalogue"))
            Rebuild((GlobalDatabase)target);
    }

    static void Rebuild(GlobalDatabase global)
    {
        string[] guids = AssetDatabase.FindAssets("t:LevelDatabase");
        var levels = new List<LevelDatabase>();
        var prefabs = new HashSet<GameObject>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelDatabase level = AssetDatabase.LoadAssetAtPath<LevelDatabase>(path);
            if (level == null) continue;

            levels.Add(level);

            AddRooms(level.rooms, prefabs);
            AddRooms(level.sideRooms, prefabs);

            if (level.furniture != null)
                foreach (var entry in level.furniture)
                    if (entry != null && entry.prefab != null)
                        prefabs.Add(entry.prefab);

            if (level.items != null)
                foreach (var entry in level.items)
                    if (entry != null && entry.prefab != null)
                        prefabs.Add(entry.prefab);
        }

        global.levelDatabases = levels;
        global.uniquePrefabs = new List<GameObject>(prefabs);
        EditorUtility.SetDirty(global);
        AssetDatabase.SaveAssets();

        Debug.Log($"Global catalogue rebuilt: {levels.Count} levels, {prefabs.Count} unique prefabs.", global);
    }

    static void AddRooms(WeightedRoom[] rooms, HashSet<GameObject> prefabs)
    {
        if (rooms == null) return;

        foreach (var entry in rooms)
            if (entry != null && entry.room != null)
                prefabs.Add(entry.room);
    }
}
