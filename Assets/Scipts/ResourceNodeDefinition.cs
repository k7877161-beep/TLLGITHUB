using UnityEngine;

[CreateAssetMenu(menuName = "The Last Lighthouse/Resources/Resource Node Definition")]
public class ResourceNodeDefinition : ScriptableObject
{
    [Header("Что добывается")]
    public ItemDefinition itemToDrop;
    [Min(1)] public int amountToDrop = 1;

    [Header("Условия добычи")]
    public ToolType requiredTool = ToolType.Axe;
    [Min(1)] public int hitsToBreak = 1;

    private void OnValidate()
    {
        amountToDrop = Mathf.Max(1, amountToDrop);
        hitsToBreak = Mathf.Max(1, hitsToBreak);

        if (itemToDrop == null)
            Debug.LogWarning($"В конфигурации {name} не назначен предмет для добычи.", this);
    }
}
