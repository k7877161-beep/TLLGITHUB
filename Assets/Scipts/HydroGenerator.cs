using UnityEngine;

public class HydroGenerator : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemDefinition repairKitItem;
    [SerializeField] private EnergySystem energySystem;

    [SerializeField] private bool isRepaired;

    public void Interact(PlayerInteractor player)
    {
        if (player == null || player.Inventory == null || energySystem == null)
        {
            if (player != null) player.SetMessage("Генератор настроен неправильно.");
            return;
        }

        if (isRepaired)
        {
            player.SetMessage("Гидрогенератор уже работает.");
            return;
        }

        if (repairKitItem == null)
        {
            player.SetMessage("Не назначен предмет для ремонта.");
            return;
        }

        if (!player.Inventory.TryRemove(repairKitItem, 1))
        {
            player.SetMessage("Нужен ремонтный набор.");
            return;
        }

        isRepaired = true;
        energySystem.SetGeneratorActive(true);
        player.SetMessage("Гидрогенератор отремонтирован! Выработка энергии началась.");
    }
}
