# Loading Screen and Flashlight Warm-up Plan

Status: not started.

Goal: hide the launch and first-flashlight stutters in builds by loading audio and warming up the flashlight behind a black screen.

## Step 1: Add a loading overlay

A full-screen black overlay with a "Loading" label inside the Demo scene. No separate loading scene and no progress bar. One new script, about 60–100 lines.

Sequence:

1. The overlay is visible from the first frame, with player input locked.
2. Load the audio and wait until it reports loaded.
3. Enable the flashlight's light, wait a few frames, then disable it. Toggle the light only, so there is no click sound and the player is not given the flashlight.
4. Start the ambience, monologue and wake-up intro together.
5. Fade out the overlay.

Changes so nothing starts early:

| Item | Now | Change |
|---|---|---|
| Monologue | Play On Awake | Turn off; the loader starts it |
| Ambience | `AmbiencePlayer.Start()` | The loader triggers it |
| Wake-up intro | `WakeUpIntro.Start()` | Hold until the loader says go |
| Subtitles | Timed from the audio source's playback position | Check that whatever calls `PlaySubtitle` still runs |

- [ ] Add the overlay canvas.
- [ ] Write the loader script.
- [ ] Make the changes in the table.

## Step 2: Test in a build

- [ ] No audio plays behind the overlay.
- [ ] The player cannot move or use the flashlight before the intro finishes.
- [ ] Monologue, intro animation and subtitles stay in step.
- [ ] No stutter on first flashlight use, including in other rooms.

## Risks

- **Start order:** the fiddliest part. Anything that slips through will play or accept input behind the overlay.
- **Warm-up coverage:** only what the camera sees during the warm-up is covered. If other rooms still stutter, point a camera at a few more spots while the screen is black.

## If the warm-up is not enough

- Save a shader variant collection after playing with the flashlight (Project Settings > Graphics) and add it to Preloaded Shaders. It needs redoing when materials change and can miss cases, especially on Windows.
- Or remove the cookie from the flashlight. This changes how the beam looks.
