
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PlayerInteractor player;
    [SerializeField] private Inventory inventory;
    [SerializeField] private EnergySystem energySystem;
    [SerializeField] private ToolSystem toolSystem;
    [SerializeField] private ItemDefinition[] itemsToDisplay;

    [Header("Размер HUD")]
    [SerializeField] private float panelWidth = 6670f;
    [SerializeField] private float rowHeight = 54f;
    [SerializeField] private float iconSize = 42f;

    [Header("Размер шрифта")]
    [SerializeField] private int titleFontSize = 30;
    [SerializeField] private int normalFontSize = 24;
    [SerializeField] private int itemFontSize = 23;
    [SerializeField] private int messageFontSize = 36;

    private GUIStyle titleStyle;
    private GUIStyle normalStyle;
    private GUIStyle itemStyle;
    private GUIStyle messageStyle;

    private void CreateStyles()
    {
        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = titleFontSize;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.white;

        normalStyle = new GUIStyle(GUI.skin.label);
        normalStyle.fontSize = normalFontSize;
        normalStyle.normal.textColor = Color.white;

        itemStyle = new GUIStyle(GUI.skin.label);
        itemStyle.fontSize = itemFontSize;
        itemStyle.normal.textColor = Color.white;

        messageStyle = new GUIStyle(GUI.skin.label);
        messageStyle.fontSize = messageFontSize;
        messageStyle.fontStyle = FontStyle.Bold;
        messageStyle.alignment = TextAnchor.MiddleCenter;
        messageStyle.wordWrap = true;
        messageStyle.normal.textColor = Color.white;
    }

    private void OnGUI()
    {
        if (titleStyle == null)
            CreateStyles();

        float panelHeight = 165f +
            (itemsToDisplay != null ? itemsToDisplay.Length * rowHeight : 0f);

        float panelX = Screen.width - panelWidth - 20f;

        GUI.Box(
            new Rect(panelX, 20f, panelWidth, panelHeight),
            ""
        );

        GUI.Label(
            new Rect(panelX + 20f, 30f, panelWidth - 40f, 42f),
            "THE LAST LIGHT",
            titleStyle
        );

        float y = 82f;

        GUI.Label(
            new Rect(panelX + 20f, y, panelWidth - 40f, 34f),
            "Энергия: " +
            (energySystem != null
                ? energySystem.CurrentEnergy.ToString("0") + "%"
                : "не подключена"),
            normalStyle
        );

        y += 40f;

        GUI.Label(
            new Rect(panelX + 20f, y, panelWidth - 40f, 34f),
            "Инструмент: " +
            (toolSystem != null
                ? toolSystem.CurrentTool.ToString()
                : "нет"),
            normalStyle
        );

        y += 45f;

        GUI.Label(
            new Rect(panelX + 20f, y, panelWidth - 40f, 34f),
            "РЕСУРСЫ",
            normalStyle
        );

        y += 38f;

        if (itemsToDisplay != null && inventory != null)
        {
            foreach (ItemDefinition item in itemsToDisplay)
            {
                if (item == null)
                    continue;

                if (item.icon != null)
                {
                    GUI.DrawTexture(
                        new Rect(panelX + 20f, y, iconSize, iconSize),
                        item.icon.texture,
                        ScaleMode.ScaleToFit
                    );
                }

                GUI.Label(
                    new Rect(
                        panelX + 75f,
                        y + 4f,
                        panelWidth - 175f,
                        36f
                    ),
                    item.displayName,
                    itemStyle
                );

                GUI.Label(
                    new Rect(
                        panelX + panelWidth - 90f,
                        y + 4f,
                        75f,
                        36f
                    ),
                    "x" + inventory.GetAmount(item),
                    itemStyle
                );

                y += rowHeight;
            }
        }
        if (player != null && !string.IsNullOrEmpty(player.LastMessage))
        {
            GUI.Label(
                new Rect(
                    20f,
                    Screen.height - 115f,
                    Screen.width - 40f,
                    85f
                ),
                player.LastMessage,
                messageStyle
            );
        }
    }
}
