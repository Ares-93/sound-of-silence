using UnityEngine;
using UnityEngine.SceneManagement;
using static SoundOfSilence.DetectiveUi;

namespace SoundOfSilence
{
    public sealed class HallwayArrival : MonoBehaviour
    {
        [SerializeField] private Texture2D photograph;
        private GUIStyle heading, text, action, door, pageTitle, entry, note, close;
        private Texture2D carKeys, mug, drawing;
        private bool lastPage, downstairs;
        private int call = -1;
        private static readonly string[] Conversation =
        {
            "Did you find my mug?",
            "Yeah. Found something else, too. Remember that picture we made Mum?",
            "The one where you drew the sea right under our feet?",
            "You made me promise everyone could swim.",
            "She kept that?",
            "Right by her bed.",
            "I can wait down here if you need a minute.",
            "Actually... do you want to come back up? I'll make us some tea.",
            "Yeah. I'd like that."
        };
        private GUIStyle caption, numeral;
        private AudioSource piano;
        private AudioClip latch;
        private bool notebook, confirmExit, remembering;
        private string destination;
        private float entered, leaving, livingFocus, kitchenFocus, bedroomFocus;

        private void Awake()
        {
            if (MemoryJourney.LivingRoom?.CollectedItem == ApartmentObject.Keys)
                carKeys = Resources.Load<Texture2D>("Props/KeysPhoto");
            if (MemoryJourney.KitchenRoom?.CollectedItem == ApartmentObject.Mug)
                mug = ApartmentGame.PrepareMug(Resources.Load<Texture2D>("SisterMug"));
            if (MemoryJourney.BedroomRoom?.CollectedItem == ApartmentObject.Drawing)
                drawing = Resources.Load<Texture2D>("ChildDrawing");
            var view = gameObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Ink;
            view.cullingMask = 0;
            gameObject.AddComponent<AudioListener>();
            AudioListener.volume = PlayerPrefs.GetInt("Muted", 0) == 1 ? 0 : PlayerPrefs.GetFloat("MasterVolume", 1);
            RainAmbience.GetOrCreate().SetMood(RainMood.Resolved);
            piano = gameObject.AddComponent<AudioSource>();
            piano.clip = Resources.Load<AudioClip>("ApartmentAudio/Gymnopedie");
            latch = Resources.Load<AudioClip>("ApartmentAudio/soundreality-opening-door-411632");
            piano.loop = true;
            piano.volume = 0;
            piano.Play();
            entered = Time.unscaledTime;
        }

        private void OnDestroy()
        {
            if (mug != null) Destroy(mug);
        }

        private void Update()
        {
            if (destination == null)
                piano.volume = Mathf.SmoothStep(0, .13f, (Time.unscaledTime - entered) / 1.6f);
            else
            {
                float t = (Time.unscaledTime - leaving) / .6f;
                piano.volume = Mathf.MoveTowards(piano.volume, 0, .25f * Time.unscaledDeltaTime);
                if (t >= 1) SceneManager.LoadScene(destination);
            }
        }

        private void Travel(string scene)
        {
            destination = scene;
            leaving = Time.unscaledTime;
            if (scene != "Credits" && latch != null) AudioSource.PlayClipAtPoint(latch, transform.position, .16f);
        }

        private void OnGUI()
        {
            if (heading == null)
            {
                heading = LabelStyle(36, Accent, true);
                caption = LabelStyle(15, LightText);
                caption.alignment = TextAnchor.MiddleCenter;
                numeral = LabelStyle(23, new Color(.73f,.61f,.45f,.65f), true);
                numeral.alignment = TextAnchor.MiddleCenter;
                text = LabelStyle(18, LightText);
                action = ButtonStyle(19, LightText);
                door = LabelStyle(30, LightText, true);
                door.alignment = TextAnchor.MiddleCenter;
                pageTitle = LabelStyle(34, Ink, true);
                entry = LabelStyle(20, Ink);
                note = LabelStyle(16, Ink);
                close = ButtonStyle(18, Ink);
            }
            Matrix4x4 original = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * scale) / 2,
                (Screen.height - 720 * scale) / 2, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            var full = new Rect(640 - Screen.width / scale / 2, 360 - Screen.height / scale / 2,
                Screen.width / scale, Screen.height / scale);
            bool solved = MemoryJourney.KitchenRoom?.CollectedItem == ApartmentObject.Mug;
            // Keep the door handles and the prints in frame on wide displays.
            float height = full.width * photograph.height / photograph.width;
            float center = (full.y + 586) * .5f;
            var photo = new Rect(full.x, center - height * .51f, full.width, height);
            GUI.DrawTexture(photo, photograph);
            Fill(full, new Color(.08f, .045f, .025f, solved ? .12f : .27f));
            for (int i = 0; i < 48; i++)
            {
                float t = i / 48f;
                Fill(new Rect(full.x, full.y, full.width * .42f * t, full.height), new Color(.06f,.04f,.02f,.031f));
                Fill(new Rect(full.xMax - full.width * .42f * t, full.y, full.width * .42f * t, full.height), new Color(.06f,.04f,.02f,.031f));
            }
            bool readyToLeave = carKeys != null && mug != null && drawing != null;
            if (downstairs && call < 0)
            {
                Fill(full, new Color(.045f,.032f,.025f,.91f));
                GUI.Label(new Rect(260,210,780,70), "On the stairs", heading);
                GUI.Label(new Rect(264,295,735,112),
                    "Megan takes the mug. Halfway up, she slips her hand through my arm, the way she used to on the walk home.", text);
                GUI.Label(new Rect(264,415,740,64), "This time we go back up together.", text);
                if (ActionButton(new Rect(257,519,240,54), "Continue", action, true) && destination == null)
                    Travel("Credits");
            }
            else if (call >= 0)
            {
                Fill(full, new Color(.04f,.025f,.02f,.83f));
                GUI.DrawTexture(new Rect(262,38,756,448), drawing, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(264,490,750,54), call % 2 == 0 ? "Megan" : "Alex", heading);
                GUI.Label(new Rect(266,550,748,75), downstairs && call == 6 ? "I can wait here if you need another minute." : Conversation[call], text);
                if (ActionButton(new Rect(261,631,300,56), call == Conversation.Length - 1 ? (downstairs ? "Walk back together" : "End call") : "Continue", action, true))
                {
                    if (++call == Conversation.Length)
                    {
                        MemoryJourney.Called = true;
                        call = -1;
                    }
                }
            }
            else if (notebook)
            {
                Fill(full, new Color(0,0,0,.56f));
                ApartmentGame.DrawNotebookPages();
                if (lastPage)
                {
                    Page(172, "Mum's bedroom", MemoryJourney.BedroomRoom, ApartmentGame.BedroomItems);
                    GUI.Label(new Rect(685,71,320,65), "Our drawing", pageTitle);
                    GUI.DrawTexture(new Rect(680,165,425,305), drawing, ScaleMode.ScaleToFit);
                    GUI.Label(new Rect(686,495,414,100), "Megan drew the people. I drew the sea.", entry);
                }
                else
                {
                    Page(172, "Living room", MemoryJourney.LivingRoom, ApartmentGame.LivingRoomItems);
                    Page(685, "Kitchen", MemoryJourney.KitchenRoom, ApartmentGame.KitchenItems);
                }
                if (drawing != null && GUI.Button(new Rect(875,77,145,45), lastPage ? "Previous" : "Next page", close))
                    lastPage = !lastPage;
                if (GUI.Button(new Rect(1030, 77, 97, 45), "Close", close)) notebook = false;
            }
            else if (confirmExit)
            {
                Fill(full, new Color(.05f,.04f,.03f,.92f));
                GUI.Label(new Rect(320,230,700,60), "End this visit?", heading);
                GUI.Label(new Rect(320,304,700,75), "Returning to the main menu clears all rooms, Alex's notes and his collected items.", text);
                if (ActionButton(new Rect(320,395,180,50), "Stay", action, true)) confirmExit = false;
                if (ActionButton(new Rect(535,395,220,50), "End visit", action))
                {
                    MemoryJourney.ClearVisit();
                    Travel("Apartment");
                    confirmExit = false;
                }
            }
            else if (destination == null)
            {
                if (readyToLeave && Stairs(full))
                {
                    downstairs = true;
                    remembering = false;
                    if (!MemoryJourney.Called) call = 0;
                }
                Room(new Rect(full.x, full.y, full.width * .224f, 586 - full.y), full.x + full.width * .303f, "Living room", "Apartment", ref livingFocus);
                Room(new Rect(full.x + full.width * .613f, full.y, full.width * .16f, 586 - full.y), full.x + full.width * .85f, "Kitchen", "Kitchen", ref kitchenFocus);
                if (solved && carKeys != null)
                    Room(new Rect(full.x + full.width * .366f, full.y, full.width * .232f, 586 - full.y),
                        full.x + full.width * .48f, "Mum's bedroom", "Bedroom", ref bedroomFocus);
                Rect frames = new Rect(full.x + full.width * .78f, full.y, full.width * .22f, photo.y + height * .50f - full.y);
                if (frames.Contains(Event.current.mousePosition))
                    DrawMarker(Event.current.mousePosition + new Vector2(15, 12), LightText);
                if (GUI.Button(frames, GUIContent.none, GUIStyle.none)) remembering = !remembering;
                Fill(new Rect(full.x,586,full.width,full.yMax-586), Ink);
                GUI.Label(new Rect(48,593,340,50), "The hallway", heading);
                GUI.Label(new Rect(50,640,552,80), remembering
                    ? "Mum made us hold those frames level. Megan stood on a stack of phone books to reach."
                    : MemoryJourney.Called ? "Megan's on the stairs. I'll meet her halfway."
                    : readyToLeave ? "Megan's waiting downstairs. I know how to start."
                    : solved
                    ? "She's still downstairs. I used to know her knock by heart."
                    : "Megan asked me to bring down her old mug. I hope Mum kept it.", text);
                Slot(682, "I", carKeys, "Car keys");
                Slot(823, "II", mug, "Megan's mug");
                Slot(964, "III", drawing, "Our drawing");
                if (readyToLeave && !MemoryJourney.Called &&
                    ActionButton(new Rect(319,597,270,42), "Call Megan", action, true))
                    call = 0;
                if (ActionButton(new Rect(1050,606,199,48), "Notebook", action, true)) notebook = true;
                if (ActionButton(new Rect(1050,658,199,44), "Main menu", action)) confirmExit = true;
            }
            float fade = destination == null ? 1 - (Time.unscaledTime - entered) / .5f : (Time.unscaledTime - leaving) / .6f;
            if (fade > 0) Fill(full, new Color(0,0,0,Mathf.Clamp01(fade)));
            GUI.matrix = original;
        }

        private bool Stairs(Rect full)
        {
            var area = new Rect(full.x + full.width * .225f, 427, full.width * .14f, 140);
            bool hover = area.Contains(Event.current.mousePosition);
            float pulse = Mathf.Sin(Time.unscaledTime * 2);
            Vector2 at = new Vector2(area.center.x - 3 * pulse, 474 + 3 * pulse);
            Matrix4x4 original = GUI.matrix;
            Matrix4x4 shaft = original * Matrix4x4.TRS(at, Quaternion.Euler(0,0,-44), Vector3.one)
                * Matrix4x4.Translate(-at);
            GUI.matrix = shaft;
            for (int pass = 0; pass < 2; pass++)
            {
                bool shadow = pass == 0;
                Color ink = shadow ? new Color(.07f,.034f,.01f,.84f) : hover ? Color.white : new Color(1,.85f,.56f,.91f + .09f * pulse);
                float t = shadow ? 5 : 2;
                Fill(new Rect(at.x - 27, at.y - t/2, 53, t), ink);
                Vector2 tip = at + Vector2.left * 26;
                foreach (float angle in arrowAngles)
                {
                    GUI.matrix = shaft * Matrix4x4.TRS(tip, Quaternion.Euler(0,0,angle), Vector3.one)
                        * Matrix4x4.Translate(-tip);
                    Fill(new Rect(tip.x - t/2, tip.y - t/2, 19, t), ink);
                    GUI.matrix = shaft;
                }
            }
            GUI.matrix = original;
            Rect label = new Rect(area.center.x - 84, 506, 168, 41);
            door.normal.textColor = Ink;
            GUI.Label(new Rect(label.x+2,label.y+2,label.width,label.height), "Downstairs", door);
            door.normal.textColor = hover ? Color.white : LightText;
            GUI.Label(label, "Downstairs", door);
            return GUI.Button(area, GUIContent.none, GUIStyle.none);
        }

        private static readonly float[] arrowAngles = { -38, 38 };

        private void Slot(float x, string number, Texture2D icon, string name)
        {
            // Photo corners leave the edges open against the hallway footer.
            Rect mount = new Rect(x - 50, 603, 100, 69);
            var brass = new Color(.85f,.68f,.44f, icon == null ? .38f : .8f);
            for (int i = 0; i < 4; i++)
            {
                bool right = (i & 1) != 0;
                bool bottom = (i & 2) != 0;
                Fill(new Rect(right ? mount.xMax - 12 : mount.x, bottom ? mount.yMax - 1 : mount.y, 12, 1), brass);
                Fill(new Rect(right ? mount.xMax - 1 : mount.x, bottom ? mount.yMax - 12 : mount.y, 1, 12), brass);
            }
            if (icon == null)
            {
                GUI.Label(mount, number, numeral);
                return;
            }
            Fill(mount, new Color(.8f,.64f,.44f,.13f));
            GUI.DrawTexture(new Rect(x - 44, 607, 88, 60), icon, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(x - 69, 674, 138, 31), name, caption);
        }

        private void Room(Rect area, float x, string title, string scene, ref float focus)
        {
            // The hit area stays still while the lettering drifts.
            float y = 351;
            float width = door.CalcSize(new GUIContent(title)).x + 24;
            var words = new Rect(x - width / 2, y - 37, width, 74);
            Vector2 cursor = Event.current.mousePosition;
            bool hover = area.Contains(cursor) || words.Contains(cursor);
            if (Event.current.type == EventType.Repaint)
            {
                focus = Mathf.MoveTowards(focus, hover ? 1 : 0, Time.unscaledDeltaTime * 4);
                float t = (Time.unscaledTime - entered) * 1.28f + (scene == "Kitchen" ? 2 : 0);
                float breath = Mathf.Sin(t);
                Rect label = words;
                label.x += 2 * Mathf.Sin(t * .73f);
                label.y += 5 * breath - focus * 5;
                float alpha = Mathf.Lerp(.76f + .09f * breath, 1, focus);
                // A diffuse shadow keeps the writing legible on the pale plaster.
                for (int i = 0; i < 8; ++i)
                {
                    float angle = i * Mathf.PI / 4;
                    var shadow = label;
                    shadow.position += new Vector2(Mathf.Cos(angle) * 2, 1 + Mathf.Sin(angle) * 2);
                    door.normal.textColor = new Color(.06f,.025f,.015f,.27f * alpha);
                    GUI.Label(shadow, title, door);
                }
                var echo = label;
                echo.position += new Vector2(3 * Mathf.Cos(t), -4 + breath);
                door.normal.textColor = new Color(1,.92f,.75f,.15f * (1 - focus));
                GUI.Label(echo, title, door);
                door.normal.textColor = new Color(1,.96f,.85f,alpha);
                GUI.Label(label, title, door);
            }
            if (GUI.Button(area, GUIContent.none, GUIStyle.none) || GUI.Button(words, GUIContent.none, GUIStyle.none))
                Travel(scene);
        }

        private void Page(float x, string title, MemoryJourney room, ApartmentObject[] items)
        {
            GUI.Label(new Rect(x,71,330,65), title, pageTitle);
            float y = 151;
            foreach (var item in items)
            {
                if (room == null || !room.HasEvidence(item)) continue;
                GUI.Label(new Rect(x,y,420,32), ApartmentGame.ItemName(item), entry);
                GUI.Label(new Rect(x,y+33,423,79), MemoryJourney.Observation(item), note);
                y += 115;
            }
            if (y == 151) GUI.Label(new Rect(x,y,420,45), "No observations yet.", note);
            if (room?.Resolved == true)
                GUI.Label(new Rect(x,611,423,55), room.Bedroom ? "Mum kept the picture we drew together." : room.Kitchen ? "Megan came for tea every Thursday." : "Mum left the lamp on for me.", note);
        }
    }
}
