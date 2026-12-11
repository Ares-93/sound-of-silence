using DG.Tweening;
using UnityEngine;

namespace SoundOfSilence
{
    internal enum RainMood { Menu, Investigation, FirstMistake, SecondMistake, Loss, Resolved }

    internal sealed class RainAmbience : MonoBehaviour
    {
        private static RainAmbience instance;
        private AudioSource source;
        private AudioLowPassFilter lowPass;

        internal static RainAmbience GetOrCreate()
        {
            if (instance == null)
                instance = new GameObject("Rain ambience").AddComponent<RainAmbience>();
            return instance;
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0;
            source.volume = .06f;
            source.clip = Resources.Load<AudioClip>("ApartmentAudio/dragon-studio-relaxing-rain-444802");

            lowPass = gameObject.AddComponent<AudioLowPassFilter>();
            lowPass.cutoffFrequency = 6500;
            if (source.clip != null)
                source.Play();
        }

        internal void SetMood(RainMood mood)
        {
            (float volume, float cutoff, float pitch) = mood switch
            {
                RainMood.Menu => (.06f, 6500f, 1f),
                RainMood.FirstMistake => (.17f, 3600f, .97f),
                RainMood.SecondMistake => (.18f, 1450f, .93f),
                RainMood.Loss => (.09f, 650f, .89f),
                RainMood.Resolved => (.10f, 5200f, 1f),
                _ => (.18f, 17000f, 1f)
            };

            DOTween.Kill(this);
            const float duration = .8f;
            DOTween.Sequence(this)
                .SetUpdate(true)
                .Append(source.DOFade(volume, duration).SetEase(Ease.InOutSine))
                .Join(source.DOPitch(pitch, duration).SetEase(Ease.InOutSine))
                .Join(DOTween.To(() => lowPass.cutoffFrequency, value => lowPass.cutoffFrequency = value,
                    cutoff, duration).SetEase(Ease.InOutSine));
        }

        private void OnDestroy()
        {
            DOTween.Kill(this);
            if (instance == this)
                instance = null;
        }
    }
}
