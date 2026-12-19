using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameKit.Singleton;

namespace GameKit.Audio
{
    // BGM(소스 2개를 번갈아 크로스페이드, 반복)과 효과음(소스 풀).
    // 효과음은 게임이 시작할 때 이름으로 등록해 두고(Register) 어느 계층에서든 이름으로 낸다(Play)
    public sealed class SoundManager : MonoSingleton<SoundManager>
    {
        private sealed class Cue
        {
            public AudioClip Clip;
            public float Volume;
            public float MinGap;
            public float ComboSeconds;
            public float PitchStep;
            public float PitchMax;
            public float Last = float.NegativeInfinity;
            public int Combo;
        }

        private readonly Dictionary<string, Cue> m_cues = new Dictionary<string, Cue>();
        private readonly AudioSource[] m_bgm = new AudioSource[2];
        private readonly List<AudioSource> m_sfx = new List<AudioSource>();
        private int m_current;
        private float m_trackVolume;
        private float m_bgmVolume = 1f;
        private Coroutine m_fade;

        // 전체 배율(0~1)
        public float BgmVolume
        {
            get => m_bgmVolume;
            set
            {
                m_bgmVolume = value;
                if (m_fade == null)
                {
                    m_bgm[m_current].volume = m_trackVolume * value;
                }
            }
        }

        public float SfxVolume { get; set; } = 1f;

        protected override void Awake()
        {
            base.Awake();
            m_bgm[0] = NewSource(true);
            m_bgm[1] = NewSource(true);
        }

        // 같은 곡이 이미 나오고 있으면 음량만 맞춘다
        public void PlayBgm(AudioClip clip, float volume, float fade = 1f)
        {
            AudioSource from = m_bgm[m_current];
            m_trackVolume = volume;

            if (from.clip == clip && from.isPlaying)
            {
                BgmVolume = m_bgmVolume;
                return;
            }

            m_current = 1 - m_current;
            AudioSource to = m_bgm[m_current];
            to.clip = clip;
            to.volume = 0f;
            to.Play();
            Fade(from, to, fade);
        }

        public void StopBgm(float fade = 1f)
        {
            Fade(m_bgm[m_current], null, fade);
        }

        // minGap 안에 다시 나면 건너뛰고, comboSeconds 안에 이어 나면 피치를 pitchStep씩(pitchMax까지) 올린다
        public void Register(string id, AudioClip clip, float volume, float minGap = 0f, float comboSeconds = 0f, float pitchStep = 0f, float pitchMax = 1f)
        {
            m_cues[id] = new Cue { Clip = clip, Volume = volume, MinGap = minGap, ComboSeconds = comboSeconds, PitchStep = pitchStep, PitchMax = pitchMax };
        }

        public void Play(string id)
        {
            Cue cue = m_cues[id];
            float since = Time.unscaledTime - cue.Last;

            if (since < cue.MinGap)
            {
                return;
            }

            cue.Combo = since < cue.ComboSeconds ? cue.Combo + 1 : 0;
            cue.Last = Time.unscaledTime;
            PlaySfx(cue.Clip, cue.Volume, Mathf.Min(cue.PitchMax, 1f + cue.PitchStep * cue.Combo));
        }

        public void PlaySfx(AudioClip clip, float volume, float pitch = 1f)
        {
            AudioSource source = m_sfx.Find(s => !s.isPlaying);

            if (source == null)
            {
                source = NewSource(false);
                m_sfx.Add(source);
            }

            source.clip = clip;
            source.volume = volume * SfxVolume;
            source.pitch = pitch;
            source.Play();
        }

        private AudioSource NewSource(bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }

        private void Fade(AudioSource from, AudioSource to, float seconds)
        {
            if (m_fade != null)
            {
                StopCoroutine(m_fade);
            }

            m_fade = StartCoroutine(FadeRoutine(from, to, seconds));
        }

        private IEnumerator FadeRoutine(AudioSource from, AudioSource to, float seconds)
        {
            float start = m_bgmVolume > 0f ? from.volume / m_bgmVolume : 0f;
            // 전환 도중에도 설정에서 바꾼 음량을 두 곡에 바로 반영한다.

            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = t / seconds;
                from.volume = start * (1f - k) * m_bgmVolume;
                if (to != null)
                {
                    to.volume = m_trackVolume * k * m_bgmVolume;
                }

                yield return null;
            }

            from.Stop();
            from.clip = null;
            if (to != null)
            {
                to.volume = m_trackVolume * m_bgmVolume;
            }

            m_fade = null;
        }
    }
}
