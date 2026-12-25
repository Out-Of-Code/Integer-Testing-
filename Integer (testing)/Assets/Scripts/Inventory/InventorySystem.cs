using System;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [Serializable]
    public class ItemStack
    {
        public InventoryItemDefinition item;
        [Min(1)] public int quantity = 1;
    }

    [Header("Item Inventory")]
    [Min(1)] public int itemCapacity = 20;
    public List<ItemStack> items = new List<ItemStack>();

    [Header("Wristband Storage")]
    [Min(0)] public int wristbandCapacity = 20;
    public List<ProgramDefinition> installedPrograms = new List<ProgramDefinition>();

    [Header("Dropping Items")]
    public Transform dropOrigin;
    public float dropForwardDistance = 1.2f;

    public int UsedItemSlots
    {
        get
        {
            int total = 0;
            foreach (ItemStack stack in items)
            {
                if (stack != null && stack.item != null)
                    total += Mathf.Max(0, stack.quantity);
            }
            return total;
        }
    }

    public int UsedProgramStorage
    {
        get
        {
            int total = 0;
            foreach (ProgramDefinition program in installedPrograms)
            {
                if (program != null)
                    total += Mathf.Max(0, program.storageCost);
            }
            return total;
        }
    }

    public int FreeItemSlots => Mathf.Max(0, itemCapacity - UsedItemSlots);
    public int FreeProgramStorage => Mathf.Max(0, wristbandCapacity - UsedProgramStorage);

    public bool AddItem(InventoryItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0 || amount > FreeItemSlots)
            return false;

        ItemStack stack = items.Find(entry => entry != null && entry.item == item);
        if (stack == null)
        {
            stack = new ItemStack { item = item, quantity = 0 };
            items.Add(stack);
        }

        stack.quantity += amount;
        return true;
    }

    public bool RemoveItem(InventoryItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        ItemStack stack = items.Find(entry => entry != null && entry.item == item);
        if (stack == null || stack.quantity < amount)
            return false;

        stack.quantity -= amount;
        if (stack.quantity <= 0)
            items.Remove(stack);

        return true;
    }

    public bool DropItem(InventoryItemDefinition item, int amount = 1)
    {
        if (item == null || item.worldPickupPrefab == null || amount <= 0)
            return false;

        if (!RemoveItem(item, amount))
            return false;

        Transform origin = dropOrigin != null ? dropOrigin : transform;
        Vector3 position = origin.position + origin.forward * dropForwardDistance;

        for (int i = 0; i < amount; i++)
        {
            Instantiate(item.worldPickupPrefab, position + Vector3.up * (0.15f * i), origin.rotation);
        }

        return true;
    }

    public bool InstallProgram(ProgramDefinition program)
    {
        if (program == null || installedPrograms.Contains(program))
            return false;

        if (program.storageCost <= 0 || program.storageCost > FreeProgramStorage)
            return false;

        installedPrograms.Add(program);
        return true;
    }

    public bool UninstallProgram(ProgramDefinition program, bool isAtShop)
    {
        if (!isAtShop || program == null)
            return false;

        return installedPrograms.Remove(program);
    }

    public void UpgradeWristbandCapacity(int additionalStorage)
    {
        if (additionalStorage > 0)
            wristbandCapacity += additionalStorage;
    }

    public bool HasItem(InventoryItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        ItemStack stack = items.Find(entry => entry != null && entry.item == item);
        return stack != null && stack.quantity >= amount;
    }
}
