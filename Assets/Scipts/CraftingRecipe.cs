using System;
using UnityEngine;

[Serializable]
public class RecipeIngredient
{
    public ItemDefinition item;
    [Min(1)] public int amount = 1;
}

[CreateAssetMenu(menuName = "The Last Light/Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public string recipeName = "Ремонтный набор";
    public RecipeIngredient[] ingredients;
    public ItemDefinition outputItem;
    [Min(1)] public int outputAmount = 1;

    private void OnValidate()
    {
        outputAmount = Mathf.Max(1, outputAmount);

        if (outputItem == null)
            Debug.LogWarning($"В рецепте {name} не назначен результат.", this);

        if (ingredients == null || ingredients.Length == 0)
            Debug.LogWarning($"В рецепте {name} нет ингредиентов.", this);
    }
}
