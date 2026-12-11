using UnityEngine;

namespace SoundOfSilence
{
    internal static class DetectiveUi
    {
        internal static readonly Color Ink = new Color(.065f, .053f, .046f);
        internal static readonly Color Accent = new Color(.84f, .68f, .46f);
        internal static readonly Color LightText = new Color(.95f, .9f, .79f);
        internal static readonly Color MutedText = new Color(.78f, .73f, .64f);

        private static Font typewriter;
        private static Font serif;
        private static bool fontsLoaded;
        private static string hoveredAction;
        private static float hoverStarted;

        internal static GUIStyle LabelStyle(int size, Color color, bool display = false)
        {
            if (!fontsLoaded)
            {
                typewriter = Resources.Load<Font>("Fonts/CourierPrime-Regular");
                serif = Resources.Load<Font>("Fonts/IMFeENrm28P");
                fontsLoaded = true;
            }

            Font font = display ? serif : typewriter;
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, wordWrap = true };
            if (font != null)
                style.font = font;
            style.normal.textColor = color;
            return style;
        }

        internal static GUIStyle ButtonStyle(int size, Color color)
        {
            var style = new GUIStyle(LabelStyle(size, color))
            {
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false
            };
            style.hover.textColor = color;
            style.active.textColor = color;
            style.focused.textColor = color;
            return style;
        }

        internal static bool ActionButton(Rect bounds, string label, GUIStyle style, bool primary = false, float inset = 6)
        {
            if (Event.current.type == EventType.Repaint)
            {
                bool hovered = GUI.enabled && bounds.Contains(Event.current.mousePosition);
                if (hovered && hoveredAction != label)
                {
                    hoveredAction = label;
                    hoverStarted = Time.unscaledTime;
                }
                else if (!hovered && hoveredAction == label)
                    hoveredAction = null;

                float motion = hovered ? Mathf.SmoothStep(0, 1, (Time.unscaledTime - hoverStarted) / .15f) : 0;
                Color color = !GUI.enabled ? MutedText * .45f : primary || hovered ? Accent : MutedText;
                var content = new GUIContent(label);
                Color previous = style.normal.textColor;
                style.normal.textColor = color;
                GUI.Label(new Rect(bounds.x + inset + 4 * motion, bounds.y, bounds.width - inset - 4, bounds.height), content, style);
                style.normal.textColor = previous;
            }
            return GUI.Button(bounds, GUIContent.none, GUIStyle.none);
        }

        internal static void DrawMarker(Vector2 center, Color color)
        {
            Fill(new Rect(center.x - 1, center.y - 3, 2, 6), color);
            Fill(new Rect(center.x - 3, center.y - 1, 2, 2), color);
            Fill(new Rect(center.x + 1, center.y - 1, 2, 2), color);
        }

        internal static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            color.a *= previous.a;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
