
using UnityEngine;

public class ResourceNode : MonoBehaviour, IInteractable
{
    [SerializeField] private ResourceNodeDefinition definition;

    [Header("Части дерева")]
    [SerializeField] private GameObject leavesObject;

    private int remainingHits;
    private bool depleted;

    private void Awake()
    {
        if (definition != null)
            remainingHits = Mathf.Max(1, definition.hitsToBreak);
        else
            Debug.LogError("У ResourceNode не назначена конфигурация ресурса.", this);
    }

    public void Interact(PlayerInteractor player)
    {
        if (player == null || player.Inventory == null || definition == null)
        {
            if (player != null)
                player.SetMessage("Ресурс настроен неправильно.");
            return;
        }

        if (depleted)
        {
            player.SetMessage("Этот ресурс уже добыт.");
            return;
        }

        if (definition.itemToDrop == null)
        {
            player.SetMessage("В конфигурации ресурса не указан предмет.");
            return;
        }

        ToolType selectedTool = player.Tools != null
            ? player.Tools.CurrentTool
            : ToolType.None;

        if (selectedTool != definition.requiredTool)
        {
            player.SetMessage("Нужен инструмент: " + definition.requiredTool);
            return;
        }

        if (remainingHits <= 1 && !player.Inventory.CanAdd(
                definition.itemToDrop, definition.amountToDrop))
        {
            player.SetMessage("В инвентаре недостаточно места.");
            return;
        }

        remainingHits--;

        if (remainingHits > 0)
        {
            player.SetMessage("Ресурс повреждён. Осталось действий: " + remainingHits);
            return;
        }

        bool added = player.Inventory.TryAdd(
            definition.itemToDrop, definition.amountToDrop);

        if (!added)
        {
            remainingHits = 1;
            player.SetMessage("Не удалось добавить ресурс. Инвентарь заполнен.");
            return;
        }

        depleted = true;

        player.SetMessage("Получено: " + definition.itemToDrop.displayName +
                          " x" + definition.amountToDrop);

        if (leavesObject != null)
        {
            leavesObject.SetActive(false);
        }

        gameObject.SetActive(false);
    }
}
