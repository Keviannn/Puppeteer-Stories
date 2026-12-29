using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour{
    // Editor variables
    [SerializeField]
    private AudioMixer audioMixer;

    #region Public calls
    public void ChangeMasterVolume(float value) {
        audioMixer.SetFloat("Master", value);
    }
    public void MusicVolume(float value) {
        audioMixer.SetFloat("Music", value);
    }

    public void ChangeEffectsVolume(float value) {
        audioMixer.SetFloat("Sfx", value);
    }

    public void ChangeEnvironmentVolume(float value) {
        audioMixer.SetFloat("Voices", value);
    }
    #endregion
}
