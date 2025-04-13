using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    //public Slider loadSlider;  // Yükleme ilerlemesini gösteren slider
    //public TextMeshProUGUI progressText;
    public string sceneName;
    //public float lerpSpeed = 5f; // Slider'ýn hareket hýzý
    //private float targetProgress = 0f; // Hedef yükleme ilerlemesi

    public void SetLoadScene(string sceneName)
    {
        this.sceneName = sceneName;
    }
    public void Load()
    {
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        // Asenkron sahne yükleme baþlatýlýr
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Sahne yüklenene kadar devam et
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // Yükleme ilerlemesini slider'a yansýt
            float progress = Mathf.Clamp01(operation.progress / 0.9f);  // Yükleme ilerlemesi 0-1 arasýnda

            //loadSlider.value = progress;
            //targetProgress = progress;
            //loadSlider.value = Mathf.Lerp(loadSlider.value, targetProgress, lerpSpeed * Time.deltaTime);
            //progressText.text = Mathf.FloorToInt(progress * 100) + "%";
            // Yükleme %90'a ulaþtýðýnda, sahneyi aktif hale getir
            if (operation.progress >= 0.9f)
            {
                // Yükleme tamamlandý, sahneyi aktif hale getir
                //loadSlider.value = 1f;
                //yield return new WaitForSeconds(0.1f);
                operation.allowSceneActivation = true;
            }

            // Bir frame bekle
            yield return null;
        }
    }
}