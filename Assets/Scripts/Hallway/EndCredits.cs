using UnityEngine;
using UnityEngine.SceneManagement;
using static SoundOfSilence.DetectiveUi;

namespace SoundOfSilence
{
    public sealed class EndCredits : MonoBehaviour
    {
        [SerializeField] private Texture2D photograph = null;
        private sealed class Page
        {
            internal readonly string Heading, Body, Source;
            internal readonly float ReadingSeconds;
            internal Page(string heading, string body, string source, float readingSeconds)
            {
                Heading = heading;
                Body = body;
                Source = source;
                ReadingSeconds = readingSeconds;
            }
        }

        private static readonly Page[] Pages =
        {
            new Page("Thursday", "I put the kettle on.\n\nMegan takes two mugs out of the cupboard without looking. I still have to open three doors to find the tea.",
                "Alex's notebook", 18),
            new Page("The morning after", "“The bustle in a house\nThe morning after death\nIs solemnest of industries\nEnacted upon earth, —”",
                "Emily Dickinson\nPoems, Series One (1890) • Time and Eternity, XXII", 17),
            new Page("What we keep", "A familiar object can bring someone close for a moment. It can hurt to see it there, too.\n\nAcross 79 studies, people described both comfort and distress in feeling connected to someone who had died.",
                "H. Hewson, N. Galbraith, C. Jones & G. Heath (2024)\nDeath Studies, 48(10), 1001–1014\ndoi.org/10.1080/07481187.2023.2223593", 30),
            new Page("After a parent dies", "In 66 interviews, some adults described growing closer to a sibling. Others described more distance, a brief reunion or no change at all.\n\nFor Alex and Megan, it starts with tea.",
                "G. L. Greif & M. E. Woolley (2015)\nJournal of Social Work in End-of-Life & Palliative Care\n11(1), 74–89 • doi.org/10.1080/15524256.2015.1021435", 30),
            new Page("On losing her mother", "“You just learn to live better with the absence, like a tree growing around an obstacle, I keep thinking.”",
                "Meghan O’Rourke\nAsk the Author Live • The New Yorker, 2011", 18),
            new Page("The apartment", "Living room     Maximilian Bungart\nHallway         Magic Fan\nKitchen         Yana Tes\nBedroom         Gabriel Cattaruzzi\nEnvelope        Kelly Sikkema",
                "Photographs from Unsplash • Unsplash License\nCropped and adapted for the game", 18),
            new Page("The things they kept", "Keys     Alejandro Navarro López • CC0\nMug      Henning Makholm • Public domain\n\nChild's drawing A\nØyvind Holmstad, 2015",
                "Wikimedia Commons • Drawing cropped, turned and shaded\nOriginal and adapted drawing licensed under CC BY-SA 4.0\ncreativecommons.org/licenses/by-sa/4.0/", 24),
            new Page("Music", "The Darkest Place\nNaturesEye • Pixabay\n\nGymnopédie No. 1\nErik Satie, performed by Kevin MacLeod",
                "Piano recording from incompetech.com • Looped and faded\nCC BY 3.0 • creativecommons.org/licenses/by/3.0/", 18),
            new Page("Sound and type", "Humming     Kunal Acharjee\nClock       blackstorm88\nWind        swiftoid\nDrawer      Davor (Freesound)\nRain        Dragon Studio\nDoor        SoundReality\nWhispers    u_5hx6qi66bg",
                "Recordings via Pixabay • Edited for the game\nIM Fell English by Igino Marini • Courier Prime Project\nUnity • DOTween by Demigiant", 23),
            new Page("The Sound of Silence", "A Game By", "Mohammad Ariz Haider", 12)
        };

        private AudioSource piano;
        private GUIStyle title, body, credit, signature, link, counter;
        private int index;
        private const float FadeSeconds = 1f;
        private float elapsed, fade, exit, entered;
        private bool paused, leaving;
        private bool Last => index == Pages.Length - 1;

        private void Awake()
        {
            var view = gameObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Ink;
            view.cullingMask = 0;
            gameObject.AddComponent<AudioListener>();
            AudioListener.volume = PlayerPrefs.GetInt("Muted", 0) == 1 ? 0 : PlayerPrefs.GetFloat("MasterVolume", 1);
            RainAmbience.GetOrCreate().SetMood(RainMood.Menu);
            piano = gameObject.AddComponent<AudioSource>();
            piano.volume = 0;
            piano.loop = true;
            piano.clip = Resources.Load<AudioClip>("ApartmentAudio/Gymnopedie");
            if (piano.clip != null) piano.Play();
        }

        private void Show(int next)
        {
            index = next;
            elapsed = fade = 0;
        }

        private void Update()
        {
            // Don't consume a page if the browser wakes up after a long stall.
            float dt = Mathf.Min(Time.unscaledDeltaTime, .25f);
            entered = Mathf.Min(1, entered + dt / 1.4f);
            fade = Mathf.Min(1, fade + dt / FadeSeconds);
            if (leaving) exit = Mathf.Min(1, exit + dt / .8f);
            piano.volume = .105f * entered * (1 - exit);
            if (exit >= 1)
            {
                MemoryJourney.ClearVisit();
                SceneManager.LoadScene("Apartment");
                return;
            }
            if (paused || leaving || entered < 1 || fade < 1) return;
            elapsed += dt;
            if (elapsed < Pages[index].ReadingSeconds) return;
            if (Last) leaving = true;
            else if (elapsed >= Pages[index].ReadingSeconds + FadeSeconds) Show(index + 1);
        }

        private void OnGUI()
        {
            if (title == null)
            {
                title = LabelStyle(54, Accent, true);
                body = LabelStyle(24, LightText);
                credit = LabelStyle(18, MutedText);
                signature = LabelStyle(46, LightText, true);
                link = ButtonStyle(19, LightText);
                counter = LabelStyle(16, MutedText);
            }
            Matrix4x4 original = GUI.matrix;
            Color color = GUI.color;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float w = Screen.width / scale, h = Screen.height / scale;
            Rect full = new Rect(640-w/2, 360-h/2, w, h);
            GUI.matrix = Matrix4x4.TRS(-full.position * scale, Quaternion.identity, new Vector3(scale,scale,1));
            if (photograph != null) GUI.DrawTexture(full, photograph, ScaleMode.ScaleAndCrop);
            Fill(full, new Color(.07f,.045f,.025f,.26f));
            // Keep the warm light on the right clear of the text.
            for (int i=0; i<64; i++)
                Fill(new Rect(full.x,full.y,660-full.x+i*9,h),new Color(.055f,.04f,.028f,.057f));

            Page page = Pages[index];
            float opacity = Mathf.SmoothStep(0,1,fade);
            if (!Last && !paused)
                opacity *= 1 - Mathf.SmoothStep(0,1,(elapsed-page.ReadingSeconds)/FadeSeconds);
            GUI.color = new Color(1,1,1,opacity);
            float x = 94, y = Last ? 216 : 116;
            GUI.Label(new Rect(x,y,765,87),page.Heading,title);
            GUI.Label(new Rect(x+3,y+106,700,263),page.Body,body);
            GUI.Label(new Rect(x+3,Last ? y+156 : 496,718,105),page.Source,Last ? signature : credit);
            GUI.color = color;
            if (!leaving)
            {
                if (index > 0 && ActionButton(new Rect(90,622,112,58),"Back",link)) Show(index-1);
                if (ActionButton(new Rect(222,622,133,58),paused ? "Resume" : "Pause",link))
                {
                    paused = !paused;
                    if (paused) elapsed = Mathf.Min(elapsed,Pages[index].ReadingSeconds-3);
                }
                if (!Last)
                {
                    if (ActionButton(new Rect(384,622,140,58),"Next",link,true)) Show(index+1);
                    if (ActionButton(new Rect(548,622,214,58),"Skip to end",link)) Show(Pages.Length-1);
                    GUI.Label(new Rect(x+3,66,270,36),$"CREDITS     {index+1:00} / {Pages.Length:00}",counter);
                }
                else if (ActionButton(new Rect(383,622,240,58),"Main menu",link,true)) leaving = true;
            }
            Fill(full,new Color(0,0,0,Mathf.Max(1-entered,exit)));
            GUI.matrix = original;
        }
    }
}
