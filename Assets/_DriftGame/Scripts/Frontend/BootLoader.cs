using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DriftGame.Frontend
{
    public sealed class BootLoader : MonoBehaviour
    {
        [SerializeField] private string garageSceneName = "Garage";
        [SerializeField, Min(0f)] private float minimumLogoSeconds = 0.8f;
        [SerializeField] private TMP_Text loadingText;

        private IEnumerator Start()
        {
            if (!Application.CanStreamedLevelBeLoaded(garageSceneName))
            {
                if (loadingText != null)
                    loadingText.text = "Garaj sahnesi bulunamadı.";

                Debug.LogError(
                    $"'{garageSceneName}' sahnesini etkin Build Profile'ın " +
                    "Scene List bölümüne ekleyin.", this);
                yield break;
            }

            // İlk açılış karesini yükleme başlamadan önce göster.
            yield return null;

            float logoStartTime = Time.realtimeSinceStartup;
            AsyncOperation load = SceneManager.LoadSceneAsync(garageSceneName);
            load.allowSceneActivation = false;

            while (load.progress < 0.9f ||
                   Time.realtimeSinceStartup - logoStartTime < minimumLogoSeconds)
            {
                yield return null;
            }

            load.allowSceneActivation = true;
        }
    }
}