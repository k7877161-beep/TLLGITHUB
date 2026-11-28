using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemDefinition item;
    public int amount;
}

public class Inventory : MonoBehaviour
{
    [Min(1)] [SerializeField] private int slotCapacity = 20;
    [SerializeField] private List<ItemStack> items = new List<ItemStack>();

    public event Action OnInventoryChanged;

    public IReadOnlyList<ItemStack> Items => items;

    private void Awake()
    {
        slotCapacity = Mathf.Max(1, slotCapacity);
        CleanInvalidStacks();
    }

    public int GetAmount(ItemDefinition item)
    {
        if (item == null) return 0;

        int total = 0;
        foreach (ItemStack stack in items)
        {
            if (stack != null && stack.item == item && stack.amount > 0)
                total += stack.amount;
        }
        return total;
    }

    public bool Has(ItemDefinition item, int amount)
    {
        return item != null && amount > 0 && GetAmount(item) >= amount;
    }

    public bool CanAdd(ItemDefinition item, int amount)
    {
        if (item == null || amount <= 0) return false;

        int freeCapacity = 0;
        foreach (ItemStack stack in items)
        {
            if (stack == null || stack.item == null || stack.amount <= 0)
                freeCapacity += item.maxStack;
            else if (stack.item == item)
                freeCapacity += Mathf.Max(0, stack.item.maxStack - stack.amount);
        }

        int usedSlots = 0;
        foreach (ItemStack stack in items)
        {
            if (stack != null && stack.item != null && stack.amount > 0)
                usedSlots++;
        }

        int emptySlots = Mathf.Max(0, slotCapacity - usedSlots);
        freeCapacity = 0;
        foreach (ItemStack stack in items)
        {
            if (stack != null && stack.item == item && stack.amount > 0)
                freeCapacity += Mathf.Max(0, item.maxStack - stack.amount);
        }
        freeCapacity += emptySlots * item.maxStack;

        return freeCapacity >= amount;
    }

    public bool TryAdd(ItemDefinition item, int amount)
    {
        if (!CanAdd(item, amount))
            return false;

        int remaining = amount;

        foreach (ItemStack stack in items)
        {
            if (stack != null && stack.item == item && stack.amount < item.maxStack)
            {
                int add = Mathf.Min(remaining, item.maxStack - stack.amount);
                stack.amount += add;
                remaining -= add;
                if (remaining == 0) break;
            }
        }

        while (remaining > 0)
        {
            int add = Mathf.Min(remaining, item.maxStack);
            items.Add(new ItemStack { item = item, amount = add });
            remaining -= add;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryRemove(ItemDefinition item, int amount)
    {
        if (!Has(item, amount))
            return false;

        int remaining = amount;

        for (int i = items.Count - 1; i >= 0; i--)
        {
            ItemStack stack = items[i];
            if (stack == null || stack.item != item) continue;

            int take = Mathf.Min(remaining, stack.amount);
            stack.amount -= take;
            remaining -= take;

            if (stack.amount <= 0)
                items.RemoveAt(i);

            if (remaining == 0) break;
        }

        OnInventoryChanged?.Invoke();
        return true;
    }

    private void CleanInvalidStacks()
    {
        for (int i = items.Count - 1; i >= 0; i--)
        {
            if (items[i] == null || items[i].item == null || items[i].amount <= 0)
                items.RemoveAt(i);
        }
    }
}
