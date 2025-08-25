using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioLibrary", menuName = "AudioLibrary")]
public class AudioLibrary : ScriptableObject
{
    public List<AudioClipData> audioClipDatas;
    public AudioClipData GetAudioClip(SoundType soundType)
    {
        return audioClipDatas.Find(c => c.soundType == soundType);
    }
}
