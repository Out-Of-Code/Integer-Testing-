using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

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
        var rooms = new HashSet<GameObject>();
        var furniture = new HashSet<GameObject>();
        var items = new HashSet<GameObject>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelDatabase level = AssetDatabase.LoadAssetAtPath<LevelDatabase>(path);
            if (level == null) continue;

            levels.Add(level);
            AddRooms(level.rooms, rooms);
            AddRooms(level.sideRooms, rooms);

            if (level.furniture != null)
                foreach (var entry in level.furniture)
                    if (entry != null && entry.prefab != null)
                        furniture.Add(entry.prefab);

            if (level.items != null)
                foreach (var entry in level.items)
                    if (entry != null && entry.prefab != null)
                        items.Add(entry.prefab);
        }

        global.levelDatabases = levels;
        global.uniqueRooms = new List<GameObject>(rooms);
        global.uniqueFurniture = new List<GameObject>(furniture);
        global.uniqueItems = new List<GameObject>(items);

        var all = new HashSet<GameObject>(rooms);
        all.UnionWith(furniture);
        all.UnionWith(items);
        global.uniquePrefabs = new List<GameObject>(all);

        EditorUtility.SetDirty(global);
        AssetDatabase.SaveAssets();

        Debug.Log($"Global catalogue rebuilt: {levels.Count} levels, {rooms.Count} rooms, {furniture.Count} furniture prefabs, {items.Count} item prefabs.", global);
    }

    static void AddRooms(WeightedRoom[] entries, HashSet<GameObject> output)
    {
        if (entries == null) return;

        foreach (var entry in entries)
            if (entry != null && entry.room != null)
                output.Add(entry.room);
    }
}
