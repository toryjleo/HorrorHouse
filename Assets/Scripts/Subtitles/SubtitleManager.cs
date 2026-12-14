using TMPro;
using UnityEngine;

/// <summary>
/// Shows subtitles in time with an AudioSource. It never plays audio: the caller does that.
/// Subtitles are hidden beyond the source's Max Distance and shrink between its Min and Max Distance.
/// Keep this component on a GameObject other than the subtitle text, which it turns on and off.
/// </summary>
public sealed class SubtitleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private AudioSource source;

    [Tooltip("Where distance is measured from. Leave empty to find the scene's active AudioListener.")]
    [SerializeField] private AudioListener listener;

    /// <summary>
    ///  The minimum scale of the text at the source's Max Distance. The text is full size at the source's Min Distance.
    /// </summary>
    private float scaleAtMaxDistance = 0.1f;

    private AudioSubtitles current;
    private int shownLine = -1;

    private void Awake()
    {
        SetVisible(false);
    }

    private void Update()
    {
        if (current != null && subtitleText != null && source != null)
        {
            int line = source.isPlaying ? FindLine(source.time) : -1;

            if (line < 0 || !TryGetDistance(out float distance) || distance > (source.maxDistance * 2 / 3))
            {
                SetVisible(false);
            }
            else
            {
                if (line != shownLine)
                {
                    shownLine = line;
                    subtitleText.text = current.Lines[line].text;
                }

                ApplyDistanceScale(distance);

                // Hide on empty lines too, so any backing on the text object goes with it.
                SetVisible(!string.IsNullOrEmpty(current.Lines[line].text));
            }
        }
    }

    /// <summary>Starts showing the lines in time with the source. Does not play audio.</summary>
    public void PlaySubtitle(AudioSubtitles data)
    {
        current = data;
        shownLine = -1;
        SetVisible(false);

        if (data == null || subtitleText == null || source == null)
        {
            Debug.LogWarning("SubtitleManager is missing its subtitle data, text or audio source.", this);
            return;
        }

        if (source.clip != data.Clip)
        {
            Debug.LogWarning($"{data.name} was written for a different clip than the one on {source.name}.", this);
        }
    }

    /// <summary>Index of the last line that has started by the given time, or -1 if none has.</summary>
    private int FindLine(float time)
    {
        int found = -1;

        for (int i = 0; i < current.Lines.Count; i++)
        {
            if (current.Lines[i].startTime <= time)
            {
                found = i;
            }
        }

        return found;
    }

    private bool TryGetDistance(out float distance)
    {
        // Search again if the listener has gone, for example after a camera switch.
        if (listener == null || !listener.isActiveAndEnabled)
        {
            listener = FindAnyObjectByType<AudioListener>();
        }

        distance = listener != null ? Vector3.Distance(listener.transform.position, source.transform.position) : 0f;
        return listener != null;
    }

    // Scales the whole text object, so line breaks stay the same at every distance.
    private void ApplyDistanceScale(float distance)
    {
        float farness = Mathf.InverseLerp(source.minDistance, source.maxDistance, distance);
        float scale = Mathf.Lerp(1f, scaleAtMaxDistance, farness);
        subtitleText.rectTransform.localScale = new Vector3(scale, scale, 1f);
    }

    private void SetVisible(bool visible)
    {
        if (subtitleText != null && subtitleText.gameObject.activeSelf != visible)
        {
            subtitleText.gameObject.SetActive(visible);
        }
    }
}
