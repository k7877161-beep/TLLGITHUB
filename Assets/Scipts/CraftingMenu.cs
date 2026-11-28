using UnityEngine;

public class CraftingMenu : MonoBehaviour
{
    [SerializeField] private CraftingSystem craftingSystem;

    public bool IsOpen { get; private set; }

    private bool previousCursorVisible;
    private CursorLockMode previousCursorLock;

    private void Update()
    {
        if (IsOpen &&
            (Input.GetKeyDown(KeyCode.F)))
        {
            Close();
        }
    }

    public void Open()
    {
        if (craftingSystem == null)
        {
            Debug.LogError("CraftingSystem не назначен в CraftingMenu.");
            return;
        }

        if (IsOpen)
            return;

        previousCursorVisible = Cursor.visible;
        previousCursorLock = Cursor.lockState;

        IsOpen = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Close()
    {
        IsOpen = false;

        Cursor.visible = previousCursorVisible;
        Cursor.lockState = previousCursorLock;
    }

    private void OnGUI()
    {
        if (!IsOpen || craftingSystem == null)
            return;

        float width = 420f;
        float height = 380f;

        Rect window = new Rect(
            (Screen.width - width) / 2,
            (Screen.height - height) / 2,
            width,
            height
        );

        GUILayout.BeginArea(window, GUI.skin.box);

        GUILayout.Space(10);
        GUILayout.Label("ВЕРСТАК", CenteredStyle());

        GUILayout.Space(15);
        GUILayout.Label("Выберите, что хотите создать:");

        CraftingRecipe[] recipes = craftingSystem.Recipes;

        if (recipes != null)
        {
            foreach (CraftingRecipe recipe in recipes)
            {
                if (recipe == null)
                    continue;

                GUILayout.Space(10);

                string recipeTitle = recipe.outputItem != null
    ? $"{recipe.outputItem.displayName} x{recipe.outputAmount}"
    : recipe.recipeName;

                GUILayout.Label(recipeTitle);

                if (recipe.ingredients != null)
                {
                    foreach (RecipeIngredient ingredient in recipe.ingredients)
                    {
                        if (ingredient == null || ingredient.item == null)
                            continue;

                        GUILayout.Label(
                            "   " + ingredient.item.displayName +
                            " x" + ingredient.amount
                        );
                    }
                }

                if (GUILayout.Button("Создать", GUILayout.Height(35)))
                {
                    craftingSystem.TryCraft(recipe);
                }
            }
        }

        GUILayout.Space(12);
        GUILayout.Label(craftingSystem.LastMessage);

        GUILayout.Space(10);

        if (GUILayout.Button("Закрыть (F)",
            GUILayout.Height(35)))
        {
            Close();
        }

        GUILayout.EndArea();
    }

    private GUIStyle CenteredStyle()
    {
        return new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22,
            fontStyle = FontStyle.Bold
        };
    }
}
