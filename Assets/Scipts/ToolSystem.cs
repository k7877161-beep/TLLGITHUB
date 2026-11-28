
using UnityEngine;

public class ToolSystem : MonoBehaviour
{
    public ToolType CurrentTool { get; private set; }

    public bool HasAxe { get; private set; }
    public bool HasPickaxe { get; private set; }

    public void PickUpTool(ToolType tool)
    {
        if (tool == ToolType.Axe)
        {
            HasAxe = true;
            CurrentTool = ToolType.Axe;
        }
        else if (tool == ToolType.Pickaxe)
        {
            HasPickaxe = true;
            CurrentTool = ToolType.Pickaxe;
        }
    }

    public void SelectTool(ToolType tool)
    {
        if (tool == ToolType.Axe && HasAxe)
            CurrentTool = ToolType.Axe;

        if (tool == ToolType.Pickaxe && HasPickaxe)
            CurrentTool = ToolType.Pickaxe;
    }
}
