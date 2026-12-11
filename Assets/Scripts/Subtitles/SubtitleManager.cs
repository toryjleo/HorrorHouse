using TMPro;
using UnityEngine;

/// <summary>
/// Shows subtitles in time with an AudioSource. It never plays audio: the caller does that.
/// Keep this component on a GameObject other than the subtitle text, which it turns on and off.
/// </summary>
public sealed class SubtitleManager : MonoBehaviour
{
    [SerializeField] private TMP_Text subtitleText;
    // TODO: I think we are looking at a circular reference
    [SerializeField] private AudioSource source;

    private AudioSubtitles current;
    private int shownLine = -1;

    private void Awake()
    {
        SetVisible(false);
    }

    private void Update()
    {
        if (current == null || subtitleText == null || source == null)
        {
            return;
        }

        int line = source.isPlaying ? FindLine(source.time) : -1;

        if (line < 0)
        {
            SetVisible(false);
            return;
        }

        if (line != shownLine)
        {
            shownLine = line;
            subtitleText.text = current.Lines[line].text;
        }

        // Hide on empty lines too, so any backing on the text object goes with it.
        SetVisible(!string.IsNullOrEmpty(current.Lines[line].text));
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

    private void SetVisible(bool visible)
    {
        if (subtitleText != null && subtitleText.gameObject.activeSelf != visible)
        {
            subtitleText.gameObject.SetActive(visible);
        }
    }
}
