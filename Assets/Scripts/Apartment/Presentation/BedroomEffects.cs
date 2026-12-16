using DG.Tweening;
using UnityEngine;

namespace SoundOfSilence
{
    internal sealed class BedroomEffects
    {
        private readonly GameObject owner;
        private readonly AudioSource clock, slide, hum;
        private readonly Texture2D flowers, pillow, drawer, recess;
        private float opening, decay;

        // Landmarks measured on the bedroom photograph at a reference width of 734.
        private static readonly Rect Bouquet = new Rect(485, 414, 155, 140);
        private static readonly Rect Cushion = new Rect(5, 544, 236, 88);
        private static readonly Rect Front = new Rect(390, 668, 232, 88);

        internal BedroomEffects(GameObject owner, Texture2D photo, AudioSource clock, AudioSource slide, AudioSource hum)
        {
            this.owner = owner;
            this.clock = clock;
            this.slide = slide;
            this.hum = hum;
            if (photo == null || !photo.isReadable) return;
            flowers = Cutout(photo, Bouquet, (x,y,c) =>
            {
                // Restrict the bright petal mask to the flower heads, away from the white sill.
                float d = Mathf.Min(Radius(x,y,.51f,.57f,.46f,.32f),
                    Radius(x,y,.29f,.35f,.24f,.19f));
                d = Mathf.Min(d, Radius(x,y,.61f,.235f,.13f,.17f));
                d = Mathf.Min(d, Radius(x,y,.82f,.46f,.15f,.12f));
                float mask = Mathf.Max(c.b - .52f, Mathf.Max(c.r - c.g - .27f, c.g - c.b - .31f));
                float tone = c.grayscale * .57f;
                return new Color(tone, tone*.78f, tone*.48f, Mathf.Clamp01(mask*10) * Mathf.Clamp01((1-d)*8));
            });
            pillow = Cutout(photo, Cushion, (x,y,c) =>
            {
                float d = Radius(x,y,.49f,.47f,.48f,.42f);
                float shade = .55f * Mathf.Exp(-4*d*d) + .16f * Mathf.Exp(-50*(d-.58f)*(d-.58f));
                return new Color(.09f,.044f,.038f,shade * Mathf.Clamp01((1-d)*6));
            });
            drawer = Cutout(photo, Front, DrawerPixel);
            recess = Cutout(photo, Front, (x,y,c) => new Color(.09f,.046f,.025f,DrawerPixel(x,y,c).a));
        }

        private static float Radius(float x, float y, float cx, float cy, float rx, float ry)
        {
            return new Vector2((x-cx)/rx,(y-cy)/ry).magnitude;
        }

        private static Color DrawerPixel(float x, float y, Color c)
        {
            float v = (y - .153f - .30f*x) / .55f;
            float u = (x - .048f + .012f*v) / .85f;
            c.a = Mathf.Clamp01(Mathf.Min(u,1-u)*150) * Mathf.Clamp01(Mathf.Min(v,1-v)*45);
            return c;
        }

        private static Texture2D Cutout(Texture2D photo, Rect rect, System.Func<float,float,Color,Color> sample)
        {
            float scale = photo.width/734f;
            int w = Mathf.RoundToInt(rect.width*scale), h = Mathf.RoundToInt(rect.height*scale);
            Color[] pixels = photo.GetPixels(Mathf.RoundToInt(rect.x*scale),
                photo.height-Mathf.RoundToInt(rect.yMax*scale),w,h);
            for (int y=0; y<h; y++)
                for (int x=0; x<w; x++)
                    pixels[y*w+x] = sample((x+.5f)/w,1-(y+.5f)/h,pixels[y*w+x]);
            var patch = new Texture2D(w,h,TextureFormat.RGBA32,true) {wrapMode=TextureWrapMode.Clamp};
            patch.SetPixels(pixels);
            patch.Apply(true,true);
            return patch;
        }

        internal void SetStage(int stage)
        {
            DOTween.Kill(this);
            clock.DOKill();
            hum.DOKill();
            if (stage != 3 && hum.isPlaying)
                hum.DOFade(0,.38f).SetUpdate(true).SetLink(owner).OnComplete(hum.Stop);
            if (stage == 0)
            {
                slide.Stop();
                opening = decay = 0;
            }
            if (stage == 1 || stage == 2)
            {
                if (!clock.isPlaying && clock.clip != null) clock.Play();
                clock.DOFade(stage == 1 ? .32f : .52f,.8f).SetUpdate(true).SetLink(owner);
            }
            else if (clock.isPlaying)
                clock.DOFade(0,stage == 3 ? .09f : .45f).SetUpdate(true).SetLink(owner).OnComplete(clock.Stop);

            if (stage == 2)
            {
                if (slide.clip != null) slide.Play();
                DOTween.Sequence(this).SetUpdate(true).SetLink(owner)
                    .Append(DOVirtual.Float(0,1,1.12f,v=>opening=v).SetEase(Ease.InOutSine))
                    .Insert(.35f,DOVirtual.Float(0,1,1.55f,v=>decay=v).SetEase(Ease.InOutSine));
            }
            if (stage == 3)
            {
                opening = decay = 1;
                if (hum.clip == null) return;
                hum.volume = 0;
                hum.Play();
                DOTween.Sequence(hum).SetUpdate(true).SetLink(owner)
                    .AppendInterval(.75f)
                    .Append(hum.DOFade(.17f,1.75f).SetEase(Ease.InOutSine))
                    .AppendInterval(7.5f)
                    .Append(hum.DOFade(0,4.4f).SetEase(Ease.InOutSine));
            }
        }

        internal void Draw(Rect photo)
        {
            if (opening <= 0 || drawer == null) return;
            float scale = photo.width / 734f;
            Rect Map(Rect rect) => new Rect(photo.position + rect.position*scale, rect.size*scale);
            Color previous = GUI.color;
            Rect front = Map(Front);
            GUI.DrawTexture(front,recess);
            front.position += new Vector2(-5,12)*opening*scale;
            GUI.DrawTexture(front,drawer);
            GUI.color = new Color(1,1,1,decay);
            GUI.DrawTexture(Map(Bouquet),flowers);
            GUI.DrawTexture(Map(Cushion),pillow);
            GUI.color = previous;
        }

        internal void Dispose()
        {
            DOTween.Kill(this);
            if (clock != null) clock.DOKill();
            if (hum != null) hum.DOKill();
            Object.Destroy(drawer);
            Object.Destroy(recess);
            Object.Destroy(flowers);
            Object.Destroy(pillow);
        }
    }
}
