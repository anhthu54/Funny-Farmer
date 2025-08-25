using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private AudioLibrary audioLibrary;
    [SerializeField] private AudioSource musicAudio;
    private List<AudioSource> sfxSources = new List<AudioSource>();

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            InitializeSFXList();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void InitializeSFXList()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject sfxObject = new GameObject("SFXAudioSource_" + i);
            sfxObject.transform.SetParent(this.transform);
            AudioSource src = sfxObject.AddComponent<AudioSource>();
            sfxSources.Add(src);
        }
    }

    public void PlaySFX(SoundType soundType)
    {
        var clipData = audioLibrary.GetAudioClip(soundType);
        if (clipData == null || clipData.audioClip == null) return;
        AudioSource src = sfxSources.Find(c => !c.isPlaying);
        if (src == null)
        {
            if (sfxSources.Count < 8)
            {
                GameObject sfxObject = new GameObject("SFXAudioSource_" + sfxSources.Count);
                sfxObject.transform.SetParent(this.transform);
                src = sfxObject.AddComponent<AudioSource>();
                sfxSources.Add(src);
            }
            else
            {
                src = sfxSources[0];
            }
        }
        src.PlayOneShot(clipData.audioClip, clipData.volume);
    }
    public void PlayMusic(SoundType soundType, float volume)
    {
        var clipData = audioLibrary.GetAudioClip(soundType);
        if (clipData != null || clipData.audioClip != null)
        {
            musicAudio.clip = clipData.audioClip;
            musicAudio.volume = volume;
            musicAudio.loop = true;
            musicAudio.Play();
        }
    }
}
