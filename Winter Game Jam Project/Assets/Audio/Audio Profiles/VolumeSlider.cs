using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] string audioChannel;
    [SerializeField] string playerPref;
    void Start()
    {
        if (PlayerPrefs.HasKey(playerPref))
        {
            LoadVolume();
        }
        else
        {
            SetVolume(audioChannel);
        }
    }
    public void SetVolume(string audioChannel)
    {
        float volume = volumeSlider.value;
        myMixer.SetFloat(audioChannel, Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat(playerPref, volume);
    }

    public void LoadVolume()
    {
        volumeSlider.value = PlayerPrefs.GetFloat(playerPref);

        SetVolume(audioChannel);
    }
}
