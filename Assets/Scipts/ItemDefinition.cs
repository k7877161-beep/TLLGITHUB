using UnityEngine;

[CreateAssetMenu(menuName = "The Last Lighthouse/Items/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    [Header("Основные данные")]
    public string itemId = "new_item";
    public string displayName = "Новый предмет";
    public ItemCategory category = ItemCategory.Resource;

    [Header("Интерфейс и хранение")]
    public Sprite icon;
    [Min(1)] public int maxStack = 20;

    private void OnValidate()
    {
        maxStack = Mathf.Max(1, maxStack);

        if (string.IsNullOrWhiteSpace(itemId))
            Debug.LogWarning($"У предмета {name} не задан itemId.", this);

        if (string.IsNullOrWhiteSpace(displayName))
            Debug.LogWarning($"У предмета {name} не задано отображаемое имя.", this);
    }
}
