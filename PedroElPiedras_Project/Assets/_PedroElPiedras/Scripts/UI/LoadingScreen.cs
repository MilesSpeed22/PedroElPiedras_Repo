using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject menuCanvas;
    [SerializeField] GameObject loadingCanvas;
    [SerializeField] Slider loadingBar;
    
    public void Playgame()
    {
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        menuCanvas.SetActive(false);
        loadingCanvas.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync("SCN_Level01");

        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            loadingBar.value = progress;

            if (operation.progress >= 0.9f)
            {
                loadingBar.value = 1f;
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
