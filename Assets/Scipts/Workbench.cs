
using UnityEngine;

public class Workbench : MonoBehaviour
{
    [SerializeField] private CraftingMenu craftingMenu;

    public void OpenWorkbench()
    {
        if (craftingMenu == null)
        {
            Debug.LogError("Не назначен CraftingMenu!");
            return;
        }

        craftingMenu.Open();
    }
}
