using UnityEngine;

namespace _Game._Scripts._Infrastructure.MonoRefs
{
    public interface IAudioSources
    {
        AudioSource SoundSource { get; }
        AudioSource MusicSource { get; }
    }
}