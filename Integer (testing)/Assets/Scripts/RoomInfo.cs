using UnityEngine;
using System.Collections.Generic;
public class RoomInstance : MonoBehaviour
{
    public WeightedRoom RoomInfo;
    [System.Serializable]
    public class roomPath
    {
        public DoorSlot exitDoor;
        public List<Transform> nodes;
    }
    [System.Serializable]
    public class ExitData
    {
        public Transform exitPoint;
        public DoorSlot doorSlot;
    }
    public List<roomPath> paths;
    public List<FurnitureSpawn> furnitureSpawns = new();
    public List<ItemSpawn> itemSpawns = new();

    public bool generatedItems = false;

    public List<Collider> spawnedFurnitureColliders = new();

    public bool generatedFurniture;
    
    public List<Transform> entries = new();
    public List<ExitData> exits = new();
    
    public List<ExitData> unusedExits = new();

    [HideInInspector]
    public ExitData chosenExit;

    void Awake()
    {
        furnitureSpawns.Clear();

        furnitureSpawns.AddRange(
            GetComponentsInChildren<FurnitureSpawn>());

        itemSpawns.Clear();
        itemSpawns.AddRange(
            GetComponentsInChildren<ItemSpawn>(true));
        Debug.Log($"Room: {name} | Found: {itemSpawns.Count}");

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            ItemSpawn spawn = child.GetComponent<ItemSpawn>();

            if (spawn != null)
                Debug.Log($"ItemSpawn found on: {child.name}", child.gameObject);
        }
        Debug.Log($"Found {itemSpawns.Count} item spawn points in {name}");
        Debug.Log("Room children: " + GetComponentsInChildren<Transform>(true).Length);
        Debug.Log("ItemSpawn components: " + FindObjectsByType<ItemSpawn>(FindObjectsSortMode.None).Length);
        entries.Clear();
        exits.Clear();

        Transform entryRoot =
            transform.Find("EntryPoints");

        Transform exitRoot =
            transform.Find("ExitPoints");

        if (entryRoot != null)
        {
            foreach (Transform t in entryRoot)
            {
                entries.Add(t);
            }
        }

        if (exitRoot != null)
        {
            foreach (Transform t in exitRoot)
            {
                ExitData data = new ExitData();

                data.exitPoint = t;

                data.doorSlot =
                    t.GetComponentInChildren<DoorSlot>();

                exits.Add(data);
            }
        }
    }

    // =====================================================
    // OVERLAP CHECK
    // =====================================================

    bool CanPlace(Transform prefabRoot)
    {
        Collider[] colliders =
            prefabRoot.GetComponentsInChildren<Collider>();

        foreach (var col in colliders)
        {
            foreach (var existing in spawnedFurnitureColliders)
            {
                if (col.bounds.Intersects(existing.bounds))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // =====================================================
    // GENERATE
    // =====================================================

    public void GenerateFurniture(WeightedFurniture[] furniturePool)
    {
        if (generatedFurniture)
            return;

        foreach (FurnitureSpawn slot in furnitureSpawns)
        {
            TrySpawnFurniture(slot, furniturePool);
        }

        generatedFurniture = true;
    }

    // =====================================================
    // SLOT SPAWN LOGIC
    // =====================================================

    void TrySpawnFurniture(
        FurnitureSpawn slot,
        WeightedFurniture[] furniturePool)
    {
        // chance check (skip only optional slots)
        if (!slot.required)
        {
            if (RunState.Value(GenerationStream.Furniture) > slot.spawnChance)
                return;
        }

        List<WeightedFurniture> valid = new();

        if (furniturePool == null)
            return;

        foreach (var furniture in furniturePool)
        {
            if (furniture == null || furniture.prefab == null || furniture.weight <= 0)
                continue;

            bool matchesType =
                slot.allowedType == FurnitureType.Any ||
                furniture.type == slot.allowedType;

            if (matchesType)
                valid.Add(furniture);
        }

        // nothing fits this slot
        if (valid.Count == 0)
        {
            if (slot.required)
            {
                Debug.LogWarning(
                    $"Required furniture missing for slot in {name}");
            }

            return;
        }

        // =====================================================
        // TRY MULTIPLE OPTIONS BEFORE FAILING SLOT
        // =====================================================

        for (int i = 0; i < 3; i++)
        {
            WeightedFurniture chosen = Pick(valid);
            if (chosen == null)
                return;

            GameObject spawned =
                Instantiate(
                    chosen.prefab,
                    slot.transform.position,
                    slot.transform.rotation,
                    slot.transform);

            // IMPORTANT: validate BEFORE committing
            if (CanPlace(spawned.transform))
            {
                slot.occupied = true;

                Collider[] cols =
                    spawned.GetComponentsInChildren<Collider>();

                spawnedFurnitureColliders.AddRange(cols);

                return;
            }

            Destroy(spawned);
        }

        // if we reach here → slot failed to place anything
    }

    // =====================================================
    // ITEM GENERATION
    // =====================================================

    public void GenerateItems(WeightedItem[] itemPool)
    {
        Debug.Log("A: Entered GenerateItems");

        Debug.Log("B: generatedItems = " + generatedItems);

        generatedItems = false;

        Debug.Log("C: Forced generatedItems false");

        if (generatedItems)
            return;

        Debug.Log("D: Passed generatedItems check");
        
        Debug.Log("E: Checking item pool");
        Debug.Log("Item pool null? " + (itemPool == null));
        Debug.Log("Item pool length: " + (itemPool?.Length ?? -1));

        if (itemPool == null || itemPool.Length == 0)
        {
            print("Nothing found");
            generatedItems = true;
            return;
        }
        Debug.Log("Item spawn points found: " + itemSpawns.Count);
        foreach (ItemSpawn slot in itemSpawns)
        {
            print("Looking at " + slot.name);
            if (slot == null || slot.occupied)
                continue;

            if (!slot.required &&
                RunState.Value(GenerationStream.Items) > slot.spawnChance)
                continue;

            List<WeightedItem> valid = new();

            foreach (WeightedItem item in itemPool)
            {
                if (item == null || item.prefab == null || item.weight <= 0)
                    continue;

                if ((slot.allowedTypes & item.type) != 0)
                    valid.Add(item);
            }

            if (valid.Count == 0)
            {
                if (slot.required)
                    Debug.LogWarning($"Required item missing for spawn point in {name}");

                continue;
            }

            int totalWeight = 0;
            foreach (WeightedItem item in valid)
                totalWeight += item.weight;

            int roll = RunState.Range(GenerationStream.Items, 0, totalWeight);

            WeightedItem chosen = valid[0];
            foreach (WeightedItem item in valid)
            {
                roll -= item.weight;
                if (roll < 0)
                {
                    chosen = item;
                    break;
                }
            }

            Instantiate(
                chosen.prefab,
                slot.transform.position,
                slot.transform.rotation,
                slot.transform);

            slot.occupied = true;
        }

        generatedItems = true;
    }

    // =====================================================
    // WEIGHTED PICK
    // =====================================================

    WeightedFurniture Pick(List<WeightedFurniture> list)
    {
        int total = 0;

        foreach (var item in list)
            total += item.weight;

        if (total <= 0)
            return null;

        int rand = RunState.Range(GenerationStream.Furniture, 0, total);

        foreach (var item in list)
        {
            rand -= item.weight;

            if (rand < 0)
                return item;
        }

        return list[0];
    }
}