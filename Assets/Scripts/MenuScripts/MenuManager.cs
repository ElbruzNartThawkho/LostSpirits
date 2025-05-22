using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance;

    public TMP_Dropdown resDropDown;
    public Slider volumeSlider, timeOut;
    public AudioMixer mixer;

    [HideInInspector] public string volume = "Volume", timeout = "timeout", resolution = "Resulotion";
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        SetStartSoundValues(); SetStartResValues();SetStartTimeout();
        volumeSlider.onValueChanged.AddListener(SetSoundValues);
        timeOut.onValueChanged.AddListener(SetTimeout);
        resDropDown.onValueChanged.AddListener(SetResolutionValues);
    }

    private void SetStartTimeout()
    {
        timeOut.value = PlayerPrefs.GetFloat(timeout, 15);
    }

    private void SetTimeout(float timeOut)
    {
        PlayerPrefs.SetFloat(timeout, timeOut);
        Debug.Log(timeOut);
    }
    private void SetStartResValues()
    {
        Resolution[] resolutions = Screen.resolutions;
        resDropDown.ClearOptions();
        foreach (Resolution res in resolutions)
        {
            string resString = res.width + " x " + res.height + " " + Convert.ToInt32(res.refreshRateRatio.value) + "Hz";
            resDropDown.options.Add(new TMP_Dropdown.OptionData(resString));
        }
        if (PlayerPrefs.HasKey(resolution))
        {
            string savedRes = PlayerPrefs.GetString(resolution);
            for (int i = 0; i < resDropDown.options.Count; i++)
            {
                if (resDropDown.options[i].text == savedRes)
                {
                    resDropDown.value = i;
                    break;
                }
            }
        }
        else
        {
            resDropDown.value = resDropDown.options.Count - 1;
        }
        resDropDown.RefreshShownValue();
    }

    public void SetResolutionValues(int index)
    {
        Resolution[] resolutions = Screen.resolutions;
        if (index >= 0 && index < resolutions.Length)
        {
            Screen.SetResolution(resolutions[index].width, resolutions[index].height, Screen.fullScreen);
            PlayerPrefs.SetString(resolution, resDropDown.options[index].text);
        }
    }
    public void SetStartSoundValues() => volumeSlider.value = PlayerPrefs.GetFloat(volume, 1);

    public void SetSoundValues(float soundLvl)
    {
        mixer.SetFloat(volume, (1 - soundLvl) * 0.8f);
        PlayerPrefs.SetFloat(volume, soundLvl);
        Debug.Log(soundLvl);
    }

    public void GoScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName); Time.timeScale = 1;
    }
    public void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); Time.timeScale = 1;
    }
    public void Exit() => Application.Quit();
}