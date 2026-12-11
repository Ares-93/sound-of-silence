using UnityEngine;
using UnityEngine.SceneManagement;
using static SoundOfSilence.DetectiveUi;

namespace SoundOfSilence
{
    public sealed class HallwayArrival : MonoBehaviour
    {
        private const string ApartmentPath = "Assets/Scenes/Apartment.unity";
        private GUIStyle heading, dialogue, button;

        private void Awake()
        {
            var view = gameObject.AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Ink;
            gameObject.AddComponent<AudioListener>();
            RainAmbience.GetOrCreate().SetMood(RainMood.Resolved);
        }

        private void OnGUI()
        {
            if (heading == null)
            {
                heading = LabelStyle(46, Accent, true);
                dialogue = LabelStyle(22, LightText);
                button = ButtonStyle(17, LightText);
            }

            Matrix4x4 original = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 900f, Screen.height / 540f);
            GUI.matrix = Matrix4x4.TRS(
                new Vector3((Screen.width - 900 * scale) / 2, (Screen.height - 540 * scale) / 2, 0),
                Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.Label(new Rect(60, 132, 760, 63), "Hallway", heading);
            GUI.Label(new Rect(60, 205, 760, 84), "Alex stands in the hallway for a moment, the letter folded in his pocket.", dialogue);
            if (ActionButton(new Rect(60, 310, 235, 40), "Replay apartment", button, true))
                SceneManager.LoadScene(SceneUtility.GetBuildIndexByScenePath(ApartmentPath));
            GUI.matrix = original;
        }
    }
}

