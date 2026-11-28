using UnityEngine;

public class LighthouseSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private EnergySystem energySystem;

    public void Interact(PlayerInteractor player)
    {
        if (energySystem == null)
        {
            if (player != null) player.SetMessage("Не назначена система энергии.");
            return;
        }

        energySystem.ToggleLighthouse();
        if (player != null)
            player.SetMessage(energySystem.LighthouseIsOn
                ? "Маяк включён. Энергия расходуется."
                : "Маяк выключен. Расход энергии остановлен.");
    }
}
