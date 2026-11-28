
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Camera viewCamera;
    [SerializeField] private Inventory inventory;
    [SerializeField] private ToolSystem toolSystem;
    [SerializeField] private CraftingMenu craftingMenu;

    [Header("Настройки")]
    [SerializeField] private float interactionDistance = 3f;

    public Inventory Inventory => inventory;
    public ToolSystem Tools => toolSystem;

    public string LastMessage { get; private set; }
        = "Исследуйте остров.";

    private void Update()
    {
        if (craftingMenu != null && craftingMenu.IsOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Q))
            TryPickUpTool(ToolType.Axe);

        if (Input.GetKeyDown(KeyCode.R))
            TryPickUpTool(ToolType.Pickaxe);

        if (Input.GetKeyDown(KeyCode.Alpha1) && toolSystem != null)
            toolSystem.SelectTool(ToolType.Axe);

        if (Input.GetKeyDown(KeyCode.Alpha2) && toolSystem != null)
            toolSystem.SelectTool(ToolType.Pickaxe);

        if (Input.GetKeyDown(KeyCode.E))
            TryInteract();

        if (Input.GetKeyDown(KeyCode.F))
            TryOpenWorkbench();
    }

    private bool TryGetTarget(out RaycastHit hit)
    {
        hit = default;

        if (viewCamera == null)
            return false;

        Ray ray = new Ray(
            viewCamera.transform.position,
            viewCamera.transform.forward
        );

        return Physics.Raycast(
            ray,
            out hit,
            interactionDistance
        );
    }

    private void TryPickUpTool(ToolType expectedTool)
    {
        if (!TryGetTarget(out RaycastHit hit))
        {
            SetMessage("Подойди ближе к инструменту.");
            return;
        }

        ToolPickup pickup =
            hit.collider.GetComponentInParent<ToolPickup>();

        if (pickup == null || pickup.toolType != expectedTool)
        {
            SetMessage("Наведись на нужный инструмент.");
            return;
        }

        pickup.PickUp(this);
    }

    private void TryInteract()
    {
        if (!TryGetTarget(out RaycastHit hit))
        {
            SetMessage("Подойди ближе к объекту.");
            return;
        }

        IInteractable target =
            hit.collider.GetComponentInParent<IInteractable>();

        if (target != null)
            target.Interact(this);
        else
            SetMessage("Здесь нечего использовать.");
    }

    private void TryOpenWorkbench()
    {
        if (!TryGetTarget(out RaycastHit hit))
        {
            SetMessage("Посмотри на верстак и подойди ближе.");
            return;
        }

        Workbench workbench =
            hit.collider.GetComponentInParent<Workbench>();

        if (workbench == null)
        {
            SetMessage("Здесь нет верстака.");
            return;
        }

        workbench.OpenWorkbench();
        SetMessage("Открыт верстак.");
    }

    public void SetMessage(string message)
    {
        LastMessage = message;
        Debug.Log(message);
    }
}
