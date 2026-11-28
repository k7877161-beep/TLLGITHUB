using UnityEngine;

public class ToolPickup : MonoBehaviour
{
    public ToolType toolType;

    public void PickUp(PlayerInteractor player)
    {
        if (player == null || player.Tools == null)
            return;

        player.Tools.PickUpTool(toolType);

        player.SetMessage(
            toolType == ToolType.Axe
            ? "Ты подобрал топор!"
            : "Ты подобрал кирку!"
        );

        Destroy(gameObject);
    }
}