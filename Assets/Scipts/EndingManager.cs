using UnityEngine;

public class EndingManager : MonoBehaviour
{
    public bool IsEnded { get; private set; }
    public string EndingMessage { get; private set; } = "";

    public void ShowGoodEnding()
    {
        if (IsEnded) return;
        IsEnded = true;
        EndingMessage = "ХОРОШАЯ КОНЦОВКА\nМаяк восстановлен! Сигнал отправлен.";
        Debug.Log(EndingMessage);
        FindFirstObjectByType<SceneTransition>()
    ?.LoadGoodEnding();
    }

    public void ShowBadEnding()
    {
        if (IsEnded) return;
        IsEnded = true;
        EndingMessage = "ПЛОХАЯ КОНЦОВКА\nЭнергия закончилась. Маяк погас.";
        Debug.Log(EndingMessage);
        FindFirstObjectByType<SceneTransition>()
    ?.LoadBadEnding();
    }

    private void OnGUI()
    {
        if (!IsEnded) return;

        GUI.Box(new Rect(Screen.width / 2f - 220, Screen.height / 2f - 70,
            440, 140), "");

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = 22;
        style.wordWrap = true;

        GUI.Label(new Rect(Screen.width / 2f - 205, Screen.height / 2f - 55,
            410, 110), EndingMessage, style);
    }
}
