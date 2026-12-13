using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    const string VolumeKey = "MasterVolume";
    public bool hide;
    Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;

        float saved = PlayerPrefs.GetFloat(VolumeKey, 1f);
        slider.SetValueWithoutNotify(saved);
        AudioListener.volume = saved;

        slider.onValueChanged.AddListener(SetVolume);
    }

    void Start()
    {
        float current = PlayerPrefs.GetFloat(VolumeKey, AudioListener.volume);
        AudioListener.volume = current;
        slider.SetValueWithoutNotify(current);
    }

    void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(SetVolume);
    }

    void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }
}
