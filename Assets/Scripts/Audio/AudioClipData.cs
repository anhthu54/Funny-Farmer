using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    Background,
    Click,
    Warning,
    Rain,
    CoinDrop,
    Harvest
}
[Serializable]
public class AudioClipData
{
    public SoundType soundType;
    public AudioClip audioClip;
    [Range(0f, 1f)] public float volume = 1f;
    public AudioClipData(SoundType soundType, AudioClip audioClip, float volume)
    {
        this.soundType = soundType;
        this.audioClip = audioClip;
        this.volume = volume;
    }
}
