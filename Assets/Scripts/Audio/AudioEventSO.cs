using System;
using UnityEngine;

namespace ByteCollector.Audio
{
    [CreateAssetMenu(fileName = "NewAudioEvent", menuName = "ByteCollector/Events/Audio Event")]
    public class AudioEventSO : ScriptableObject
    {
        public event Action<AudioClip, float> OnAudioRequested;

        public void Raise(AudioClip clip, float volumeScale = 1.0f)
        {
            if (clip == null) return;
            OnAudioRequested?.Invoke(clip, Mathf.Clamp01(volumeScale));
        }
    }
}