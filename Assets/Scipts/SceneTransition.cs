
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Номера сцен")]
    [SerializeField] private int badEndingScene = 2;
    [SerializeField] private int goodEndingScene = 3;

    private bool endingStarted = false;

    public void LoadBadEnding()
    {
        if (endingStarted) return;

        endingStarted = true;
        StartCoroutine(LoadSceneAfterDelay(badEndingScene));
    }

    public void LoadGoodEnding()
    {
        if (endingStarted) return;

        endingStarted = true;
        StartCoroutine(LoadSceneAfterDelay(goodEndingScene));
    }

    private IEnumerator LoadSceneAfterDelay(int sceneIndex)
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(sceneIndex);
    }
}
