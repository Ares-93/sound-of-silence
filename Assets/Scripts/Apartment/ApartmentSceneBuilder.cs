using UnityEngine;

public sealed class ApartmentSceneBuilder : MonoBehaviour
{
    [SerializeField] private string nextScene = "Assets/Scenes/Hallway.unity";
    [SerializeField] private Texture2D background = null;
    [SerializeField] private bool kitchen;
    [SerializeField] private bool bedroom;

    private void Awake()
    {
        var view = gameObject.AddComponent<Camera>();
        view.clearFlags = CameraClearFlags.SolidColor;
        view.backgroundColor = new Color(.035f, .038f, .043f);
        view.cullingMask = 0;
        gameObject.AddComponent<AudioListener>();

        var game = gameObject.AddComponent<SoundOfSilence.ApartmentGame>();
        Texture2D roomPhoto = background != null
            ? background
            : Resources.Load<Texture2D>("BungartApartmentColor");
        game.Initialize(roomPhoto, nextScene, kitchen, bedroom);
    }
}
