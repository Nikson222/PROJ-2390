using System;
using System.Collections.Generic;
using _Game._Scripts._Infrastructure.Configs;
using _Game._Scripts._Infrastructure.Constants;
using _Game._Scripts._Infrastructure.Data;
using _Game._Scripts._Infrastructure.MonoRefs;
using _Game._Scripts._Infrastructure.SaveLoad;
using DG.Tweening;
using UnityEngine;

namespace _Game._Scripts._Infrastructure.Services
{
    public class AudioService : ISavable, Zenject.IInitializable
    {
        private readonly AudioSource _soundSource;
        private readonly AudioSource _musicSource;
        private readonly AudioConfig _config;

        private readonly Dictionary<SoundType, List<AudioClip>> _soundClipsByType = new Dictionary<SoundType, List<AudioClip>>();

        private float _savedMusicVolume;
        private float _savedSoundVolume;

        public float SoundVolume
        {
            get => _savedSoundVolume;
            set
            {
                _savedSoundVolume = value;
                if (_soundSource != null)
                    _soundSource.volume = value;
            }
        }

        public float MusicVolume
        {
            get => _savedMusicVolume;
            set
            {
                _savedMusicVolume = value;
                if (_musicSource != null)
                    _musicSource.volume = value;
            }
        }

        public Type DataType => typeof(AudioData);
        public string SavePath => SavePathConstants.AudioSavePath;

        public AudioService(IAudioSources sources, AudioConfig config)
        {
            _soundSource = sources.SoundSource;
            _musicSource = sources.MusicSource;
            _config = config;
        }

        public void Initialize()
        {
            BuildSoundCache();

            if (_musicSource != null)
                _musicSource.volume = _savedMusicVolume;

            if (_soundSource != null)
                _soundSource.volume = _savedSoundVolume;
        }

        public void PlaySound(SoundType type)
        {
            if (_soundSource == null)
                return;

            if (!_soundClipsByType.TryGetValue(type, out List<AudioClip> clips))
                return;

            if (clips == null || clips.Count == 0)
                return;

            int index = UnityEngine.Random.Range(0, clips.Count);
            AudioClip clip = clips[index];

            if (clip == null)
                return;

            _soundSource.PlayOneShot(clip);
        }

        public void PlayMusic(bool withFade = true)
        {
            if (_musicSource == null)
                return;

            if (_config == null || _config.MusicClips == null || _config.MusicClips.Count == 0)
                return;

            int index = UnityEngine.Random.Range(0, _config.MusicClips.Count);
            AudioClip clip = _config.MusicClips[index];

            if (clip == null)
                return;

            _musicSource.DOKill();
            _musicSource.clip = clip;
            _musicSource.Play();

            if (!withFade)
            {
                _musicSource.volume = _savedMusicVolume;
                return;
            }

            _musicSource.volume = 0f;
            DOTween
                .To(() => _musicSource.volume, x => _musicSource.volume = x, _savedMusicVolume, 1f)
                .SetEase(Ease.InOutSine);
        }

        public void StopMusic(bool withFade = true)
        {
            if (_musicSource == null)
                return;

            _musicSource.DOKill();

            if (!withFade)
            {
                _musicSource.Stop();
                return;
            }

            DOTween
                .To(() => _musicSource.volume, x => _musicSource.volume = x, 0f, 1f)
                .SetEase(Ease.InOutSine)
                .OnComplete(() =>
                {
                    _musicSource.Stop();
                    _musicSource.volume = _savedMusicVolume;
                });
        }

        public void MuteMusic()
        {
            if (_musicSource != null)
                _musicSource.mute = true;
        }

        public void UnMuteMusic()
        {
            if (_musicSource != null)
                _musicSource.mute = false;
        }

        public void MuteSound()
        {
            if (_soundSource != null)
                _soundSource.mute = true;
        }

        public void UnMuteSound()
        {
            if (_soundSource != null)
                _soundSource.mute = false;
        }

        public object GetData()
        {
            float music = _musicSource != null ? _musicSource.volume : _savedMusicVolume;
            float sound = _soundSource != null ? _soundSource.volume : _savedSoundVolume;

            return new AudioData(music, sound);
        }

        public void SetData(object data)
        {
            if (data is not AudioData audioData)
                return;

            MusicVolume = audioData.MusicVolume;
            SoundVolume = audioData.SoundVolume;
        }

        public void SetInitialData()
        {
            if (_config == null)
                return;

            MusicVolume = _config.StartMusicVolume;
            SoundVolume = _config.StartSoundVolume;
        }

        private void BuildSoundCache()
        {
            _soundClipsByType.Clear();

            if (_config == null || _config.Sounds == null)
                return;

            for (int i = 0; i < _config.Sounds.Count; i++)
            {
                SoundConfig entry = _config.Sounds[i];
                if (entry == null || entry.Clip == null)
                    continue;

                if (!_soundClipsByType.TryGetValue(entry.Type, out List<AudioClip> list))
                {
                    list = new List<AudioClip>();
                    _soundClipsByType.Add(entry.Type, list);
                }

                list.Add(entry.Clip);
            }
        }
    }
}
