using System;
using DG.Tweening;

namespace SoundOfSilence
{
    internal sealed class ApartmentTransitions
    {
        internal const float BlackoutStart = 1.25f;
        internal const float BlackoutEnd = 1.65f;
        internal const float LossScreenStart = 1.9f;

        internal float Inspection { get; private set; }
        internal float Dimming { get; private set; }
        internal float Keys { get; private set; }
        internal float LossTime { get; private set; }
        internal float Daylight { get; private set; }
        internal bool EndingReady { get; private set; }

        private Tween inspection;
        private Tween dimming;

        internal void OpenInspection()
        {
            inspection?.Kill();
            Inspection = 0;
            inspection = TweenValue(0, 1, .24f, value => Inspection = value);
        }

        internal void DimRoom(int misses, Action onComplete = null)
        {
            dimming?.Kill();
            dimming = TweenValue(Dimming, misses, .72f, value => Dimming = value, Ease.InOutSine);
            if (onComplete != null)
                dimming.OnComplete(() => onComplete());
        }

        internal void RevealKeys()
        {
            DimRoom(0);
            Keys = 0;
            TweenValue(0, 1, .65f, value => Keys = value, Ease.OutSine);
        }

        internal void PlayLoss(Action onBlackout)
        {
            DimRoom(2);
            EndingReady = false;
            DOTween.Sequence(this)
                .SetUpdate(true)
                .Append(DOVirtual.Float(0, LossScreenStart, LossScreenStart, value => LossTime = value).SetEase(Ease.Linear))
                .InsertCallback(BlackoutEnd, () => onBlackout())
                .OnComplete(() => EndingReady = true);
        }

        internal void PlayWin()
        {
            EndingReady = false;
            DOTween.Sequence(this)
                .SetUpdate(true)
                .AppendInterval(.2f)
                .Append(DOVirtual.Float(0, 1, .65f, value => Daylight = value).SetEase(Ease.InOutSine))
                .OnComplete(() => EndingReady = true);
        }

        internal void Reset()
        {
            DOTween.Kill(this);
            inspection = null;
            dimming = null;
            Inspection = 0;
            Dimming = 0;
            Keys = 0;
            LossTime = 0;
            Daylight = 0;
            EndingReady = false;
        }

        private Tween TweenValue(float from, float to, float duration, TweenCallback<float> setter,
            Ease ease = Ease.OutCubic)
        {
            return DOVirtual.Float(from, to, duration, setter)
                .SetTarget(this)
                .SetUpdate(true)
                .SetRecyclable(false)
                .SetEase(ease);
        }
    }
}
