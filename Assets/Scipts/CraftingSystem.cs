
using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private CraftingRecipe[] recipes;

    public string LastMessage { get; private set; }
        = "Выберите рецепт.";

    public CraftingRecipe[] Recipes => recipes;

    public bool TryCraft(CraftingRecipe recipe)
    {
        if (inventory == null || recipe == null ||
            recipe.outputItem == null ||
            recipe.ingredients == null ||
            recipe.ingredients.Length == 0 ||
            recipe.outputAmount <= 0)
        {
            LastMessage = "Рецепт или инвентарь настроен неправильно.";
            return false;
        }

        if (!CanCraft(recipe))
        {
            LastMessage = "Не хватает ресурсов или места в инвентаре.";
            return false;
        }

        foreach (RecipeIngredient ingredient in recipe.ingredients)
        {
            if (!inventory.TryRemove(ingredient.item, ingredient.amount))
            {
                LastMessage = "Не удалось списать ресурсы.";
                return false;
            }
        }

        if (!inventory.TryAdd(recipe.outputItem, recipe.outputAmount))
        {
            LastMessage = "Не удалось добавить результат.";
            return false;
        }

        LastMessage = "Создано: " + recipe.outputItem.displayName +
                      " x" + recipe.outputAmount;

        return true;
    }

    private bool CanCraft(CraftingRecipe recipe)
    {
        if (inventory == null || recipe == null ||
            recipe.outputItem == null ||
            recipe.ingredients == null ||
            recipe.ingredients.Length == 0 ||
            recipe.outputAmount <= 0)
            return false;

        Dictionary<ItemDefinition, int> required =
            new Dictionary<ItemDefinition, int>();

        foreach (RecipeIngredient ingredient in recipe.ingredients)
        {
            if (ingredient == null || ingredient.item == null ||
                ingredient.amount <= 0)
                return false;

            if (!required.ContainsKey(ingredient.item))
                required.Add(ingredient.item, 0);

            required[ingredient.item] += ingredient.amount;
        }

        foreach (KeyValuePair<ItemDefinition, int> pair in required)
        {
            if (!inventory.Has(pair.Key, pair.Value))
                return false;
        }

        return inventory.CanAdd(recipe.outputItem, recipe.outputAmount);
    }
}
