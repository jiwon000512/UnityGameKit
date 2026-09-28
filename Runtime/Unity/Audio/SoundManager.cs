using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameKit.Singleton;

namespace GameKit.Audio
{
    // BGM(소스 2개를 번갈아 크로스페이드, 반복)과 효과음(소스 풀). 클립은 부르는 쪽이 넘긴다
    public sealed class SoundManager : MonoSingleton<SoundManager>
    {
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
            float start = from.volume;
            float target = m_trackVolume * m_bgmVolume;

            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                float k = t / seconds;
                from.volume = start * (1f - k);
                if (to != null)
                {
                    to.volume = target * k;
                }

                yield return null;
            }

            from.Stop();
            from.clip = null;
            if (to != null)
            {
                to.volume = target;
            }

            m_fade = null;
        }
    }
}
