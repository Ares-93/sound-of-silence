using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using static SoundOfSilence.DetectiveUi;

namespace SoundOfSilence
{
    public sealed class ApartmentGame : MonoBehaviour
    {
        private string nextScene;

        private const float Width = 1280;
        private const float PanelHeight = 720;
        private const float FooterHeight = 130;
        private const float MinHeight = 720;
        private const float MaxHeight = PanelHeight + FooterHeight;
        private const float WhisperVolume = .20f;
        private static readonly Rect EnvelopePlacement = new Rect(.424f, .655f, .105f, .061f);
        private static readonly Rect EnvelopePatch = new Rect(.397f, .610f, .178f, .152f);
        private static readonly Rect KeysPlacement = new Rect(.579f, .353f, .039f, .038f);
        private static readonly Rect PrintPlacement = new Rect(.005f, .116f, .134f, .268f);
        private static readonly Color Paper = new Color(.96f, .94f, .86f);
        private static readonly Color PaperInk = new Color(.16f, .20f, .23f);
        private static readonly Color PaperRule = new Color(.38f, .52f, .60f, .30f);
        private static readonly Color MarkedPaper = new Color(.83f, .77f, .52f, .55f);
        private static readonly ApartmentObject[] EvidenceItems =
        {
            ApartmentObject.Photo, ApartmentObject.Lamp, ApartmentObject.Letter, ApartmentObject.Shelf
        };

        private readonly MemoryJourney journey = new MemoryJourney();
        private readonly ApartmentTransitions transitions = new ApartmentTransitions();
        private readonly List<ApartmentObject> selected = new List<ApartmentObject>(2);
        private Texture2D apartment;
        private Texture2D agedApartment;
        private Texture2D wiltedApartment;
        private Texture2D ruinedApartment;
        private Texture2D daylightApartment;
        private Texture2D envelope, envelopeInCushion, timerPhoto, keys;
        private Texture2D featheredEnvelope, roomBackdrop;
        private AudioSource menuMusic, whispers, doorSound;
        private RainAmbience rain;
        private Rect photoBounds;
        private Rect roomBounds;
        private Rect viewportBounds;
        private float notebookHover, doorHover;
        private bool sideTabPressed;
        private GUIStyle heading, body, small, button;
        private GUIStyle notebookTitle, notebookBody, notebookSmall, notebookButton;
        private bool journalOpen;
        private bool timerOpen;
        private Deduction? explanation;
        private string routeMessage;
        private string hoveredObject;

        public void Initialize(Texture2D background, string destinationScene)
        {
            apartment = background;
            agedApartment = Resources.Load<Texture2D>("BungartApartmentAged");
            wiltedApartment = Resources.Load<Texture2D>("BungartApartmentWilted");
            ruinedApartment = Resources.Load<Texture2D>("BungartApartmentRuined");
            daylightApartment = Resources.Load<Texture2D>("BungartApartmentDaylight");
            nextScene = destinationScene;
            envelope = Resources.Load<Texture2D>("Props/EnvelopePhoto");
            if (background != null && background.name == "BungartApartmentColor")
                envelopeInCushion = Resources.Load<Texture2D>("Props/EnvelopeInCushion");
            if (envelopeInCushion != null && envelopeInCushion.isReadable)
            {
                featheredEnvelope = BuildEnvelopePatch(envelopeInCushion);
                roomBackdrop = BuildRoomBackdrop(envelopeInCushion);
            }
            timerPhoto = Resources.Load<Texture2D>("Props/LampTimerCloseup");
            keys = Resources.Load<Texture2D>("Props/KeysPhoto");
            menuMusic = CreateAudioSource("natureseye-the-darkest-place-120191", .12f, true);
            if (menuMusic.clip != null)
                menuMusic.Play();
            rain = RainAmbience.GetOrCreate();
            rain.SetMood(RainMood.Menu);
            whispers = CreateAudioSource("u_5hx6qi66bg-strange-whispers-415245", WhisperVolume, false);
            doorSound = CreateAudioSource("soundreality-opening-door-411632", .23f, false);
        }

        private AudioSource CreateAudioSource(string resource, float volume, bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.volume = volume;
            source.loop = loop;
            source.clip = Resources.Load<AudioClip>("ApartmentAudio/" + resource);
            return source;
        }

        private void StopWhisper()
        {
            whispers.DOKill();
            whispers.Stop();
        }

        private void PlayWhisper()
        {
            if (whispers.clip == null)
                return;

            StopWhisper();
            float duration = whispers.clip.length;
            float fadeIn = Mathf.Min(.25f, duration * .25f);
            float fadeOut = Mathf.Min(.8f, duration * .5f);
            whispers.volume = 0;
            whispers.Play();
            DOTween.Sequence(whispers)
                .SetLink(gameObject)
                .SetUpdate(true)
                .Append(whispers.DOFade(WhisperVolume, fadeIn).SetEase(Ease.OutSine))
                .AppendInterval(duration - fadeIn - fadeOut)
                .Append(whispers.DOFade(0, fadeOut).SetEase(Ease.InOutSine));
        }

        private void FadeOutAmbience(AudioSource source)
        {
            source.DOKill();
            if (source.isPlaying)
                source.DOFade(0, .42f).SetUpdate(true).SetLink(gameObject).OnComplete(source.Stop);
        }

        private void OnDestroy()
        {
            transitions.Reset();
            Destroy(featheredEnvelope);
            Destroy(roomBackdrop);
        }

        private void OnGUI()
        {
            if (heading == null)
            {
                heading = LabelStyle(55, Accent, true);
                body = LabelStyle(22, LightText);
                small = LabelStyle(17, MutedText);
                button = ButtonStyle(17, LightText);
                notebookTitle = LabelStyle(36, PaperInk, true);
                notebookBody = LabelStyle(21, PaperInk);
                notebookSmall = LabelStyle(16, PaperInk);
                notebookButton = ButtonStyle(16, PaperInk);
            }

            float scale = Mathf.Min(Screen.width / Width, Screen.height / MinHeight);
            float height = Mathf.Clamp(Screen.height / scale, MinHeight, MaxHeight);
            Matrix4x4 previousMatrix = GUI.matrix;
            float left = (Screen.width - Width * scale) / 2;
            float top = (Screen.height - height * scale) / 2;
            viewportBounds = new Rect(-left / scale, -top / scale, Screen.width / scale, Screen.height / scale);
            roomBounds = new Rect(viewportBounds.x, viewportBounds.y, viewportBounds.width,
                viewportBounds.height - FooterHeight);
            if (apartment != null)
            {
                float fit = Mathf.Max(roomBounds.width / apartment.width, roomBounds.height / apartment.height);
                // At extreme aspect ratios keep the framed print, lamp and envelope in reach.
                fit = Mathf.Min(fit, roomBounds.width / (.96f * apartment.width),
                    roomBounds.height / (.62f * apartment.height));
                float w = apartment.width * fit;
                float h = apartment.height * fit;
                float offsetY = Mathf.Clamp((roomBounds.height - h) * .5f,
                    -h * .105f, Mathf.Max(0, roomBounds.height - h));
                photoBounds = new Rect(roomBounds.center.x - w * .5f, roomBounds.y + offsetY, w, h);
            }
            GUI.matrix = Matrix4x4.TRS(
                new Vector3(left, top, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));

            if (apartment != null && journey.State != ApartmentState.Prologue && journey.State != ApartmentState.Title)
            {
                DrawRoomBackdrop();
                GUI.BeginGroup(roomBounds);
                photoBounds.position -= roomBounds.position;
                GUI.DrawTexture(photoBounds, envelopeInCushion != null ? envelopeInCushion : apartment);
                if (Event.current.type == EventType.Repaint)
                {
                    if (journey.State == ApartmentState.Investigating || journey.State == ApartmentState.Lost ||
                        (journey.State == ApartmentState.Escaped && transitions.Daylight < 1))
                        DrawRoomDetails();
                    if (journey.State == ApartmentState.Escaped)
                        DrawRoomLayer(daylightApartment, transitions.Daylight);
                }
                photoBounds.position += roomBounds.position;
                GUI.EndGroup();
            }
            else if (journey.State != ApartmentState.Title)
                Fill(roomBounds, Ink);

            switch (journey.State)
            {
                case ApartmentState.Title:
                    DrawTitle(viewportBounds);
                    break;
                case ApartmentState.Prologue:
                    DrawPrologue();
                    break;
                case ApartmentState.Investigating:
                    DrawInvestigation();
                    break;
                case ApartmentState.Lost:
                    if (transitions.EndingReady)
                        DrawEnding("The door stays locked", "Try again", Begin);
                    break;
                case ApartmentState.Escaped:
                    if (transitions.EndingReady)
                        DrawEnding("Morning", "Step into the hallway", ContinueToHallway);
                    break;
            }

            GUI.matrix = previousMatrix;
        }

        private void DrawTitle(Rect viewport)
        {
            if (apartment != null)
            {
                GUI.DrawTexture(viewport, apartment, ScaleMode.ScaleAndCrop);
                Fill(viewport, new Color(.02f, .017f, .015f, .46f));
            }
            else
                Fill(viewport, Ink);

            Matrix4x4 previous = GUI.matrix;
            GUI.matrix *= Matrix4x4.Translate(new Vector3(0, viewport.yMax - 720, 0));
            GUI.Label(new Rect(98, 450, 650, 75), "The Sound of Silence", heading);
            GUI.Label(new Rect(101, 533, 690, 34), "Alex Graves returns to his mother's apartment after the funeral.", small);
            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && apartment != null;
            if (ActionButton(new Rect(101, 574, 218, 46), "Start", button, true))
                journey.ShowPrologue();
            GUI.enabled = wasEnabled;
            if (apartment == null)
                GUI.Label(new Rect(341, 578, 390, 34), "The apartment image could not be loaded.", small);
            GUI.matrix = previous;
        }

        private void DrawPrologue()
        {
            Fill(viewportBounds, Ink);
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix *= Matrix4x4.Translate(new Vector3(0, viewportBounds.center.y - MinHeight / 2, 0));
            if (ActionButton(new Rect(194, 26, 140, 42), "Back", button))
                journey.ReturnToTitle();

            GUI.Label(new Rect(190, 89, 900, 82), "After the funeral", heading);
            GUI.Label(new Rect(194, 184, 880, 105),
                "It's past midnight. Alex is outside his mother's apartment with her keys in his hand. He told his sister he'd only be a minute.", body);
            DrawPrologueStep(318, "Explore", "Hover over the room. A small brass marker shows what you can click to inspect.");
            DrawPrologueStep(394, "Collect clues", "Alex writes down what he finds. Open Notebook to reread his observations.");
            DrawPrologueStep(470, "Test a theory", "Mark two clues that support an explanation. Choose a theory and submit it.");
            GUI.Label(new Rect(194, 554, 886, 56),
                "Explore at your own pace. You only lose an attempt when you submit a wrong theory. Three wrong theories end the visit.", small);
            if (ActionButton(new Rect(194, 611, 224, 46), "Enter apartment", button, true))
                Begin();
            GUI.matrix = previous;
        }

        private void DrawPrologueStep(float y, string action, string description)
        {
            GUI.Label(new Rect(194, y, 188, 38), action, body);
            GUI.Label(new Rect(388, y + 2, 690, 64), description, body);
        }

        private void Begin()
        {
            journey.Begin();
            FadeOutAmbience(menuMusic);
            StopWhisper();
            rain.SetMood(RainMood.Investigation);
            journalOpen = false;
            timerOpen = false;
            transitions.Reset();
            selected.Clear();
            explanation = null;
            routeMessage = "";
        }

        private void DrawInvestigation()
        {
            float footer = roomBounds.yMax;
            Fill(new Rect(viewportBounds.x, footer, viewportBounds.width, FooterHeight), Ink);
            if (!timerOpen)
                GUI.Label(new Rect(34, footer + 26, 982, 82), journey.Message, body);
            if (journalOpen || timerOpen)
            {
                DrawInspectionPanel();
                return;
            }

            if (journey.EvidenceCount == 0)
                GUI.Label(new Rect(34, footer + 89, 720, 29), "Hover over objects to find what you can inspect.", small);

            float menuTop = roomBounds.center.y - 53;
            if (SideTab(menuTop, true))
            {
                journalOpen = true;
                transitions.OpenInspection();
                return;
            }

            if (SideTab(menuTop + 56, false))
            {
                journey.Inspect(ApartmentObject.Door);
                if (journey.State == ApartmentState.Escaped)
                {
                    StopWhisper();
                    if (doorSound.clip != null)
                        doorSound.Play();
                    transitions.PlayWin();
                }
            }

            hoveredObject = null;
            DrawHotspots();
            if (hoveredObject != null)
                GUI.Label(new Rect(774, footer + 89, 250, 29), hoveredObject, small);
        }

        private bool SideTab(float y, bool notebook)
        {
            Rect hit = new Rect(viewportBounds.xMax - 68, y, 52, 50);
            bool hovered = hit.Contains(Event.current.mousePosition);
            if (Event.current.rawType == EventType.MouseDown && Event.current.button == 0 && hovered)
                sideTabPressed = true;
            if (Event.current.rawType == EventType.MouseUp || Event.current.rawType == EventType.MouseLeaveWindow)
                sideTabPressed = false;
            if (Event.current.type == EventType.Repaint)
            {
                ref float progress = ref (notebook ? ref notebookHover : ref doorHover);
                progress = Mathf.MoveTowards(progress, hovered ? 1 : 0, Time.unscaledDeltaTime * 6);
                float lift = Mathf.SmoothStep(0, 1, progress);
                float press = sideTabPressed && hovered ? 2 : 0;
                Vector2 origin = hit.center - new Vector2(12, 15) + Vector2.up * (press - 3 * lift);
                Color shadow = new Color(.07f, .045f, .025f, .76f);
                DrawSideIcon(origin + new Vector2(1, 2), notebook, shadow, lift);
                DrawSideIcon(origin, notebook, Color.Lerp(Accent, LightText, lift), lift);
                if (progress > 0)
                {
                    string label = notebook ? "Notebook" : "Front door";
                    float width = button.CalcSize(new GUIContent(label)).x + 4;
                    Rect caption = new Rect(hit.x - width + 4 * (1 - lift), hit.y, width, hit.height);
                    Color tint = GUI.color;
                    GUI.color = new Color(tint.r, tint.g, tint.b, tint.a * lift);
                    Color previous = button.normal.textColor;
                    button.normal.textColor = shadow;
                    GUI.Label(new Rect(caption.x + 1, caption.y + 2, width, hit.height), label, button);
                    button.normal.textColor = LightText;
                    GUI.Label(caption, label, button);
                    button.normal.textColor = previous;
                    GUI.color = tint;
                }
            }
            return GUI.Button(hit, GUIContent.none, GUIStyle.none);
        }

        private static void DrawSideIcon(Vector2 origin, bool notebook, Color color, float hover)
        {
            float x = origin.x;
            float y = origin.y;
            Fill(new Rect(x, y, 24, 2), color);
            Fill(new Rect(x, y + 2, 2, 28), color);
            Fill(new Rect(x + 22, y + 2, 2, 28), color);
            if (notebook)
            {
                Fill(new Rect(x, y + 28, 24, 2), color);
                Fill(new Rect(x + 5, y + 2, 2, 26), color);
                Fill(new Rect(x + 15, y + 2, 4, 8 + 4 * hover), color);
            }
            else
            {
                Fill(new Rect(x + 5, y + 4, 2, 25), color);
                float swing = 5 * hover;
                Fill(new Rect(x + 6, y + 4, 13 - swing, 2), color);
                Fill(new Rect(x + 18 - swing, y + 5, 2, 24), color);
                Fill(new Rect(x + 14 - swing, y + 16, 3, 2), color);
            }
        }
        private void DrawInspectionPanel()
        {
            float progress = transitions.Inspection;
            Fill(new Rect(viewportBounds.x, viewportBounds.y, viewportBounds.width, roomBounds.yMax - viewportBounds.y),
                new Color(.01f, .01f, .01f, .68f * progress));
            float scale = Mathf.Min(1, roomBounds.height / PanelHeight);
            Matrix4x4 previous = GUI.matrix;
            Color previousColor = GUI.color;
            GUI.color = new Color(previousColor.r, previousColor.g, previousColor.b, previousColor.a * progress);
            GUI.matrix *= Matrix4x4.TRS(new Vector3((Width - Width * scale) / 2,
                roomBounds.y + (roomBounds.height - PanelHeight * scale) / 2 + 14 * (1 - progress), 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            if (journalOpen)
                DrawJournal();
            else
                DrawTimerInspection();
            GUI.color = previousColor;
            GUI.matrix = previous;
        }

        private void DrawRoomDetails()
        {
            float lossElapsed = transitions.LossTime;
            if (journey.State == ApartmentState.Lost && lossElapsed >= ApartmentTransitions.BlackoutEnd)
            {
                Fill(new Rect(Vector2.zero, roomBounds.size), Color.black);
                if (transitions.EndingReady)
                    DrawRoomLayer(ruinedApartment, 1);
                return;
            }

            float decay = Mathf.Clamp01(transitions.Dimming - 1f);
            float wilt = journey.State == ApartmentState.Lost ? Mathf.SmoothStep(0, 1, lossElapsed / .52f) : 0;
            DrawRoomLayer(agedApartment, decay);
            DrawRoomLayer(wiltedApartment, wilt);

            if (envelopeInCushion == null)
                DrawProp(envelope, EnvelopePlacement, new Color(.86f, .81f, .71f));
            else if (featheredEnvelope != null)
            {
                float covered = 1 - (1 - decay) * (1 - wilt);
                if (covered > 0)
                {
                    Color previous = GUI.color;
                    GUI.color = new Color(1, 1, 1, covered);
                    GUI.DrawTexture(PhotoRect(EnvelopePatch), featheredEnvelope);
                    GUI.color = previous;
                }
            }
            if (journey.Resolved)
                DrawProp(keys, KeysPlacement, new Color(.84f, .74f, .58f, transitions.Keys));
            Fill(photoBounds, new Color(.05f, .037f, .03f, .21f * transitions.Dimming));
            if (journey.State == ApartmentState.Lost)
            {
                float blackout = Mathf.InverseLerp(ApartmentTransitions.BlackoutStart, ApartmentTransitions.BlackoutEnd, lossElapsed);
                Fill(photoBounds, new Color(0, 0, 0, blackout));
            }
        }

        private void DrawRoomBackdrop()
        {
            if (roomBackdrop == null || (journey.State == ApartmentState.Lost &&
                transitions.LossTime >= ApartmentTransitions.BlackoutEnd))
                return;

            float darkness = 1 - .22f * transitions.Dimming;
            if (journey.State == ApartmentState.Lost)
                darkness *= 1 - Mathf.InverseLerp(ApartmentTransitions.BlackoutStart,
                    ApartmentTransitions.BlackoutEnd, transitions.LossTime);
            Color previous = GUI.color;
            GUI.color = new Color(.29f * darkness, .25f * darkness, .22f * darkness);
            GUI.DrawTexture(new Rect(viewportBounds.x, viewportBounds.y, viewportBounds.width,
                roomBounds.yMax - viewportBounds.y), roomBackdrop);
            GUI.color = previous;
        }

        private static Texture2D BuildEnvelopePatch(Texture2D source)
        {
            int x = Mathf.RoundToInt(EnvelopePatch.x * source.width);
            int y = Mathf.RoundToInt((1 - EnvelopePatch.yMax) * source.height);
            int width = Mathf.RoundToInt(EnvelopePatch.width * source.width);
            int height = Mathf.RoundToInt(EnvelopePatch.height * source.height);
            Color[] pixels = source.GetPixels(x, y, width, height);
            for (int row = 0; row < height; row++)
            {
                float vertical = Mathf.Min(row, height - 1 - row) / (height * .18f);
                for (int col = 0; col < width; col++)
                {
                    float horizontal = Mathf.Min(col, width - 1 - col) / (width * .18f);
                    pixels[row * width + col].a = Mathf.SmoothStep(0, 1, Mathf.Min(horizontal, vertical));
                }
            }
            var patch = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            patch.SetPixels(pixels);
            patch.Apply(false, true);
            return patch;
        }

        private static Texture2D BuildRoomBackdrop(Texture2D source)
        {
            const int width = 8;
            const int height = 5;
            var backdrop = new Texture2D(width, height, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color average = (source.GetPixelBilinear((x + .25f) / width, (y + .25f) / height)
                        + source.GetPixelBilinear((x + .75f) / width, (y + .25f) / height)
                        + source.GetPixelBilinear((x + .25f) / width, (y + .75f) / height)
                        + source.GetPixelBilinear((x + .75f) / width, (y + .75f) / height)) * .25f;
                    backdrop.SetPixel(x, y, average);
                }
            }
            backdrop.Apply(false, true);
            return backdrop;
        }

        private void DrawRoomLayer(Texture2D layer, float opacity)
        {
            if (layer == null || opacity <= 0)
                return;

            Color previous = GUI.color;
            GUI.color = new Color(1, 1, 1, opacity);
            GUI.DrawTexture(photoBounds, layer);
            GUI.color = previous;
        }

        private void DrawHotspots()
        {
            Hotspot(ApartmentObject.Photo, PrintPlacement);
            Hotspot(ApartmentObject.Lamp, new Rect(.625f, .033f, .122f, .15f));
            Hotspot(ApartmentObject.Lamp, new Rect(.684f, .183f, .07f, .71f));
            Hotspot(ApartmentObject.Lamp, new Rect(.682f, .893f, .105f, .058f), "Lamp timer");
            Hotspot(ApartmentObject.Shelf, new Rect(.319f, .207f, .24f, .187f));
            if (journey.Resolved && keys != null)
                Hotspot(ApartmentObject.Keys, KeysPlacement);
            Hotspot(ApartmentObject.Letter, EnvelopePlacement);
        }

        private Rect PhotoRect(Rect normalized)
        {
            return new Rect(photoBounds.x + normalized.x * photoBounds.width,
                photoBounds.y + normalized.y * photoBounds.height,
                normalized.width * photoBounds.width, normalized.height * photoBounds.height);
        }

        private void DrawProp(Texture2D texture, Rect placement, Color tint)
        {
            if (texture == null)
                return;

            Color previous = GUI.color;
            GUI.color = tint;
            GUI.DrawTexture(PhotoRect(placement), texture, ScaleMode.ScaleToFit);
            GUI.color = previous;
        }

        private void Hotspot(ApartmentObject item, Rect normalized, string hoverLabel = null)
        {
            Rect bounds = PhotoRect(normalized);
            bounds.yMin = Mathf.Max(bounds.yMin, roomBounds.yMin);
            bounds.yMax = Mathf.Min(bounds.yMax, roomBounds.yMax);
            if (bounds.height <= 0)
                return;
            if (GUI.Button(bounds, GUIContent.none, GUIStyle.none))
            {
                journey.Inspect(item);
                timerOpen = item == ApartmentObject.Lamp && timerPhoto != null;
                if (timerOpen)
                    transitions.OpenInspection();
            }

            if (bounds.Contains(Event.current.mousePosition))
            {
                hoveredObject = hoverLabel ?? ItemName(item);
                float y = Mathf.Min(bounds.yMax + 3, roomBounds.yMax - 3);
                DrawMarker(new Vector2(bounds.center.x, y),
                    new Color(Accent.r, Accent.g, Accent.b, .82f));
            }
        }

        private void DrawTimerInspection()
        {
            Fill(new Rect(218, 148, 844, 398), Ink);
            GUI.DrawTexture(new Rect(236, 166, 362, 362), timerPhoto, ScaleMode.ScaleToFit);
            GUI.Label(new Rect(636, 204, 392, 75), "Lamp timer", heading);
            GUI.Label(new Rect(641, 299, 365, 110),
                "Set to go off at 10 p.m. The override switch is taped down.", body);
            if (ActionButton(new Rect(633, 447, 183, 43), "Back to room", button))
                timerOpen = false;
        }

        private void DrawJournal()
        {
            if (Event.current.type == EventType.Repaint)
                DrawNotebookPages();
            GUI.Label(new Rect(177, 68, 435, 55), "Alex's notebook", notebookTitle);
            GUI.Label(new Rect(682, 68, 280, 55), "Working theory", notebookTitle);
            if (NotebookButton(new Rect(1000, 76, 105, 33), "Close"))
                journalOpen = false;

            float row = 151;
            for (int index = 0; index < EvidenceItems.Length; index++)
            {
                ApartmentObject item = EvidenceItems[index];
                if (!journey.HasEvidence(item))
                    continue;

                bool marked = selected.Contains(item);
                if (marked)
                    Fill(new Rect(177, row, 441, 108), MarkedPaper);
                GUI.Label(new Rect(187, row + 4, 307, 30), ItemName(item), notebookBody);
                GUI.Label(new Rect(187, row + 37, 420, 70), MemoryJourney.Observation(item), notebookSmall);
                if (!journey.Resolved && NotebookButton(new Rect(510, row + 5, 98, 28), marked ? "Unmark" : "Mark"))
                {
                    if (marked)
                        selected.Remove(item);
                    else if (selected.Count < 2)
                        selected.Add(item);
                }
                row += 117;
            }

            if (journey.EvidenceCount == 0)
                GUI.Label(new Rect(187, 151, 420, 60),
                    "No observations yet. Close the notebook and click objects in the room to collect clues.", notebookSmall);

            GUI.Label(new Rect(682, 151, 423, 67), "Why was the lamp still on after midnight?", notebookBody);
            if (journey.Resolved)
            {
                GUI.Label(new Rect(682, 229, 423, 90), "She left it on for me. I'd always figured she was asleep by the time I got in.", notebookBody);
                return;
            }

            ChooseExplanation(new Rect(682, 229, 423, 44), Deduction.SheWantedItToLookOccupied, "She wanted the place to look occupied.");
            ChooseExplanation(new Rect(682, 281, 423, 44), Deduction.SheWasWaitingUp, "She left it on for me.");
            ChooseExplanation(new Rect(682, 333, 423, 44), Deduction.SheForgot, "She forgot to turn it off.");
            GUI.Label(new Rect(682, 407, 423, 32), $"Marked observations  {selected.Count} / 2", notebookSmall);
            GUI.Label(new Rect(682, 439, 423, 32),
                $"Guesses left  {MemoryJourney.MaxWrongDeductions - journey.WrongDeductions}", notebookSmall);

            bool wasEnabled = GUI.enabled;
            GUI.enabled = wasEnabled && selected.Count == 2 && explanation.HasValue;
            if (NotebookButton(new Rect(682, 485, 423, 49), "Submit theory"))
            {
                journey.Submit(selected[0], selected[1], explanation.Value);
                if (journey.Resolved)
                {
                    rain.SetMood(RainMood.Resolved);
                    transitions.RevealKeys();
                }
                else if (journey.State == ApartmentState.Lost)
                {
                    rain.SetMood(RainMood.Loss);
                    transitions.PlayLoss(StopWhisper);
                }
                else
                {
                    bool secondMistake = journey.WrongDeductions == 2;
                    rain.SetMood(secondMistake ? RainMood.SecondMistake : RainMood.FirstMistake);
                    transitions.DimRoom(journey.WrongDeductions, secondMistake ? PlayWhisper : null);
                }
                selected.Clear();
                explanation = null;
                journalOpen = false;
            }
            GUI.enabled = wasEnabled;

            if (journey.EvidenceCount < 2)
                GUI.Label(new Rect(682, 550, 423, 52), "Find at least two clues in the room before submitting a theory.", notebookSmall);
            else if (selected.Count < 2)
                GUI.Label(new Rect(682, 550, 423, 52), "Use Mark on two observations that support your theory.", notebookSmall);
            else if (!explanation.HasValue)
                GUI.Label(new Rect(682, 550, 423, 52), "Choose a theory to go with the two clues you marked.", notebookSmall);
        }

        private void DrawNotebookPages()
        {
            var leather = new Color(.24f, .15f, .09f);
            Fill(new Rect(117, 34, 1047, 664), leather);
            Fill(new Rect(128, 24, 1025, 684), leather);

            var thread = new Color(.66f, .48f, .27f);
            for (int x = 135; x < 1150; x += 13)
            {
                Fill(new Rect(x, 32, 7, 1), thread);
                Fill(new Rect(x, 698, 7, 1), thread);
            }
            for (int y = 46; y < 690; y += 13)
            {
                Fill(new Rect(125, y, 1, 7), thread);
                Fill(new Rect(1155, y, 1, 7), thread);
            }

            var pageEdges = new Color(.75f, .69f, .57f);
            Fill(new Rect(143, 54, 995, 625), pageEdges);
            Fill(new Rect(146, 675, 989, 1), new Color(.64f, .58f, .49f));
            Fill(new Rect(143, 45, 506, 626), Paper);
            Fill(new Rect(655, 45, 483, 626), Paper);
            for (int y = 142; y < 658; y += 23)
            {
                Fill(new Rect(165, y, 459, 1), PaperRule);
                Fill(new Rect(672, y, 444, 1), PaperRule);
            }

            // Narrow bands suggest the pages curving down into the binding.
            Fill(new Rect(635, 45, 37, 626), new Color(.32f, .23f, .15f, .07f));
            Fill(new Rect(643, 45, 20, 626), new Color(.32f, .23f, .15f, .13f));
            Fill(new Rect(650, 45, 4, 626), new Color(.29f, .20f, .12f, .30f));
        }

        private void ChooseExplanation(Rect bounds, Deduction value, string label)
        {
            if (NotebookButton(bounds, label, explanation == value))
                explanation = value;
        }

        private bool NotebookButton(Rect bounds, string label, bool marked = false)
        {
            if (Event.current.type == EventType.Repaint)
            {
                var content = new GUIContent(label);
                bool hovered = GUI.enabled && bounds.Contains(Event.current.mousePosition);
                Color color = !GUI.enabled ? new Color(.48f, .44f, .39f) :
                    hovered || marked ? new Color(.49f, .25f, .16f) : PaperInk;
                if (marked)
                {
                    float width = Mathf.Min(bounds.width, notebookButton.CalcSize(content).x + 20);
                    Fill(new Rect(bounds.x, bounds.center.y - 10, width, 20), MarkedPaper);
                }
                Color previous = notebookButton.normal.textColor;
                notebookButton.normal.textColor = color;
                GUI.Label(new Rect(bounds.x + 8, bounds.y, bounds.width - 8, bounds.height),
                    content, notebookButton);
                notebookButton.normal.textColor = previous;
            }
            return GUI.Button(bounds, GUIContent.none, GUIStyle.none);
        }

        private void DrawEnding(string title, string actionLabel, System.Action action)
        {
            float footer = roomBounds.yMax;
            Fill(new Rect(viewportBounds.x, footer, viewportBounds.width, FooterHeight), Ink);
            GUI.Label(new Rect(31, footer + 10, 925, 65), title, heading);
            string caption = string.IsNullOrEmpty(routeMessage) ? journey.Message : routeMessage;
            GUI.Label(new Rect(36, footer + 77, 920, 42), caption, small);
            if (ActionButton(new Rect(990, footer + 40, 256, 48), actionLabel, button, true))
                action();
        }

        private void ContinueToHallway()
        {
            int index = SceneUtility.GetBuildIndexByScenePath(nextScene);
            if (index >= 0)
                SceneManager.LoadScene(index);
            else
                routeMessage = "The hallway scene is missing from the build list.";
        }

        private static string ItemName(ApartmentObject item)
        {
            switch (item)
            {
                case ApartmentObject.Photo: return "Framed print";
                case ApartmentObject.Letter: return "Envelope";
                case ApartmentObject.Lamp: return "Floor lamp";
                case ApartmentObject.Shelf: return "Shelf";
                case ApartmentObject.Keys: return "Keys";
                default: return "Front door";
            }
        }

    }
}
