using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace OperationZero
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Slider progressBar;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private string nextScene = "Lobby";
        [SerializeField] private float minimumDisplayTime = 3f;

        private IEnumerator Start()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayIntroMusic();

            float elapsed = 0f;
            if (progressBar != null) progressBar.value = 0f;
            if (statusLabel != null) statusLabel.text = "INICIANDO OPERACIÓN";

            AsyncOperation operation = SceneManager.LoadSceneAsync(nextScene);
            if (operation == null)
            {
                if (statusLabel != null) statusLabel.text = "No se encontró la escena: " + nextScene;
                yield break;
            }

            operation.allowSceneActivation = false;
            while (!operation.isDone)
            {
                elapsed += Time.deltaTime;
                float sceneProgress = Mathf.Clamp01(operation.progress / 0.9f);
                float timeProgress = Mathf.Clamp01(elapsed / minimumDisplayTime);
                float shown = Mathf.Min(sceneProgress, timeProgress);

                if (progressBar != null) progressBar.value = shown;
                if (statusLabel != null)
                    statusLabel.text = shown < 1f ? "CARGANDO " + Mathf.RoundToInt(shown * 100f) + "%" : "PREPARADO";

                if (operation.progress >= 0.9f && elapsed >= minimumDisplayTime)
                {
                    if (progressBar != null) progressBar.value = 1f;
                    operation.allowSceneActivation = true;
                }
                yield return null;
            }
        }
    }
}
