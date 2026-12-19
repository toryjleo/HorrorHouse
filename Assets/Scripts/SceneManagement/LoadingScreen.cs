using System.Collections;
using AdventurePuzzleKit;
using AdventurePuzzleKit.FlashlightSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hides the first-run stutters behind a black overlay: loads audio, warms up the flashlight,
/// then waits for Space and cuts straight to the ambience and wake-up intro.
/// Add to one GameObject in the scene. It builds its own overlay and finds the other components itself.
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class LoadingScreen : MonoBehaviour
{
    [Tooltip("Sounds whose clips are loaded before anything starts (ambience and the wake-up sound).")]
    [SerializeField] private Sound[] soundsToLoad;
    [SerializeField] private int warmUpFrames = 3;
    [SerializeField] private string readyText = "Space - Wake Up";
    [SerializeField] private KeyCode wakeKey = KeyCode.Space;

    private WakeUpIntro wakeUp;
    private AmbiencePlayer ambience;
    private GameObject overlay;
    private TMP_Text label;

    // Awake runs before every Start, so the intro and ambience can be held before they begin.
    private void Awake()
    {
        wakeUp = FindAnyObjectByType<WakeUpIntro>();
        ambience = FindAnyObjectByType<AmbiencePlayer>();
        if (wakeUp != null) wakeUp.HoldStart();
        if (ambience != null) ambience.HoldStart();
        BuildOverlay();
    }

    private IEnumerator Start()
    {
        yield return null; // Let every Start run, so the intro has locked input.

        foreach (Sound sound in soundsToLoad)
        {
            if (sound == null || sound.clip == null) continue;
            sound.clip.LoadAudioData();
            while (sound.clip.loadState == AudioDataLoadState.Loading) yield return null;
            if (sound.clip.loadState == AudioDataLoadState.Failed)
                Debug.LogWarning("LoadingScreen: failed to load " + sound.clip.name, this);
        }

        // Light only: no click sound, and the player is not given the flashlight.
        Light spot = FlashlightController.instance != null ? FlashlightController.instance.Spotlight : null;
        if (spot != null)
        {
            // The flashlight follows the gameplay camera, so render through it as well. The intro camera
            // is in the bed and may not see the cone, which would leave the light culled and nothing warmed.
            Camera view = wakeUp != null ? wakeUp.GameplayCamera : null;
            bool viewWasOn = view != null && view.enabled;
            if (view != null) view.enabled = true;

            bool wasOn = spot.enabled;
            spot.enabled = true;
            for (int i = 0; i < warmUpFrames; i++) yield return null;
            spot.enabled = wasOn;

            if (view != null) view.enabled = viewWasOn;
        }

        label.text = readyText;
        while (!Input.GetKeyDown(wakeKey)) yield return null;

        // Hard cut: the overlay goes and the intro and ambience start on the same frame.
        Destroy(overlay);
        if (ambience != null) ambience.Begin();
        if (wakeUp != null) wakeUp.Begin();
    }

    private void BuildOverlay()
    {
        var canvasObject = new GameObject("Loading Overlay", typeof(Canvas));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        overlay = canvasObject;

        var background = new GameObject("Black", typeof(Image)).GetComponent<Image>();
        background.transform.SetParent(canvasObject.transform, false);
        background.color = Color.black;
        Stretch(background.rectTransform);

        // TODO: Clean up later when you create the a finalized loading screen.
        label = new GameObject("Label", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.transform.SetParent(canvasObject.transform, false);
        label.text = string.Empty;
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 36;
        label.color = Color.white;
        label.raycastTarget = false;
        Stretch(label.rectTransform);
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
