using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One subtitle line or non-speech caption. It stays on screen until the next line starts.
/// Leave the text empty to clear the screen during a pause.
/// </summary>
[Serializable]
public struct SubtitleLine
{
    [Min(0f)] public float startTime;        // seconds from the start of the clip
    [TextArea(2, 4)] public string text;
}

/// <summary>
/// Timed subtitle lines for a single audio clip. Lines must be in start-time order.
/// </summary>
[CreateAssetMenu(fileName = "New Audio Subtitles", menuName = "Audio Subtitles")]
public sealed class AudioSubtitles : ScriptableObject
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private SubtitleLine[] lines;

    public AudioClip Clip => clip;
    public IReadOnlyList<SubtitleLine> Lines => lines ?? Array.Empty<SubtitleLine>();

    private void OnValidate()
    {
        // Warn only: re-sorting would make entries jump around while they are being typed.
        for (int i = 0; i < Lines.Count; i++)
        {
            float startTime = lines[i].startTime;

            if (i > 0 && startTime < lines[i - 1].startTime)
            {
                Debug.LogWarning($"{name}: line {i} starts before line {i - 1}.", this);
            }

            if (clip != null && startTime > clip.length)
            {
                Debug.LogWarning($"{name}: line {i} starts after the clip ends ({clip.length:F2}s).", this);
            }
        }
    }
}
