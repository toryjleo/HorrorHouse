# Subtitle System Plan

Subtitles for the fifth-ending monologue (`Audio/Voice/Monologue.ogg`, 2:34), and nothing else. Two pieces: an `AudioSubtitles` ScriptableObject (the data) and a `SubtitleManager` (shows it on screen).

**The caller plays the audio. The manager only follows the source.**

## Scope

- **In:** spoken lines and non-speech captions for the monologue.
- **Out:** Walkman and other clips, speaker names, an on/off setting.

## 1. `AudioSubtitles` (ScriptableObject)

Create menu: `Horror House/Audio Subtitles`.

```csharp
[Serializable]
public struct SubtitleLine
{
    [Min(0f)] public float startTime;        // seconds from the start of the clip
    [TextArea(2, 4)] public string text;
}

[CreateAssetMenu(fileName = "New Audio Subtitles", menuName = "Horror House/Audio Subtitles")]
public sealed class AudioSubtitles : ScriptableObject
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private SubtitleLine[] lines;
}
```

- `[Serializable]` on the struct is what makes the array editable in the Inspector.
- A line stays up until the next line's `startTime`. The last one stays until the clip ends.
- A line with empty text clears the screen, which covers pauses without an end-time field.
- Non-speech captions are ordinary lines, for example `[door slams]`. No extra field or code. They are timed against the monologue clip, so they can only caption sounds heard while it plays.
- `OnValidate` warns if start times are out of order or past the end of the clip. It does not re-sort, so entries don't jump around while you type.

## 2. `SubtitleManager` (MonoBehaviour)

**References**
- `TMP_Text` for the subtitle, hidden by default
- The `AudioSource` to follow (`fifthEndingSource`)

**API**

| Method | Behaviour |
|---|---|
| `PlaySubtitle(AudioSubtitles data)` | Starts showing the lines in time with the source. Does not play audio. |

**Each frame, once started**
1. If the source is playing, turn on the TMP object and show the last line whose `startTime <= source.time`.
2. Otherwise, turn the TMP object off.

Only set the text when the line changes. If the source's clip is not `data.clip`, log a warning in `PlaySubtitle`.

Reading `source.time` means the text cannot drift from the audio, and the manager needs no pause or end-of-clip handling of its own.

## 3. UI

- A `TextMeshProUGUI` near the bottom centre, with word wrap and an outline or dark backing so it reads in a dark house.
- Its canvas sorts below the pause menu.

## 4. Wiring

`EndGameManager` calls `fifthEndingSource.Play()` and then invokes `fifthEndingEvent`. Add `SubtitleManager.PlaySubtitle` with the monologue asset to that event in the Inspector. No change to `EndGameManager` is needed.

## 5. Implementation order

1. `AudioSubtitles` and `SubtitleLine`
2. `SubtitleManager`
3. TMP object and manager in `Demo.unity`
4. A subtitle asset for the monologue with a few lines, to check timing and gaps
5. Wire the event, then fill in the full transcript and captions

New scripts go in `Assets/Scripts/Subtitles/`, the asset in `Assets/ScriptableObjects/Subtitles/`.

## Existing behaviour to be aware of

Pausing the game does not pause the monologue: nothing pauses that source. Subtitles will keep pace with it behind the pause menu. Changing this is outside this plan.
