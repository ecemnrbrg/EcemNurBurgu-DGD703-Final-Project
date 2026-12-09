# Peel Party

> A cozy, satisfying puzzle game where you peel a pile of stacked stickers off a gift box, but only the ones on top come off cleanly.

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1
**Figma board:** https://www.figma.com/design/O2POWZpNGIhIdVkoR8GrsT

## 1. Concept

Peel Party is a single-level puzzle game about peeling stickers. In the middle of the screen there is a gift box covered in 30 colourful stickers that overlap each other. The player turns the box around and peels the stickers off one by one. Only a sticker with nothing on top of it comes off cleanly; if the player pulls a sticker that is still covered, it rips. The goal is to clean the whole box before the 2-minute timer runs out, without ripping 3 stickers.

## 2. Core Mechanic

- **The player:** rotates the gift box and drags stickers to peel them off. The stickers are stacked, so the player has to find the one on top and peel them in the right order.
- **Win when:** all 30 stickers are peeled off before the timer reaches 0.
- **Lose when:** the 2-minute timer reaches 0, or 3 stickers rip (pulling a sticker that is still covered rips it and costs 1 of the 3 hearts).

Scoring: +100 for each sticker, bonus stickers give +50 or +100, and the time left gives extra points and 1–3 stars at the end.

## 3. Controls

| Key / Input | Action |
|---|---|
| Left mouse button: click and drag a sticker | Peel the sticker |
| A / D | Rotate the box left / right |
| W / S | Tilt the box up / down (to see the top and bottom) |
| Left mouse button: drag on the background | Rotate the box freely |
| ESC | Pause / Resume |
| Left mouse button: click | Press menu buttons |

## 4. UI Vision

- **What should the UI feel like?** Playful, soft and bouncy, like a sticker book: pastel colours, chunky rounded buttons with a small 3D lip and big friendly numbers. The gift box is the star in the middle of the screen, so the UI stays at the edges.
- **Which games inspired the UI and what did I take from each?**
  - *Remove Sticker 3D* (main reference): a cube covered in stacked stickers, a "Stickers x / y" progress bar and chunky pastel buttons.
  - *Royal Match*: bouncy buttons and a juicy win screen where the stars pop in one by one.
  - *Monument Valley*: one object in the centre that the player turns around, soft pastel colours and almost no UI.
  - *A Little to the Left*: cozy, satisfying tidy-up puzzles with calm and simple menus.
  - *Unpacking*: every small action feels good thanks to tactile sounds and tiny animations.
- **How does the UI help the player?** The progress bar (top centre) shows how many stickers are left. The timer (top left) and the hearts under it show how much time and how many mistakes are left, and the score is top right. Covered stickers look a little darker with a small lock icon, so the player can see at a glance which stickers can't be peeled yet. The timer turns red and shakes in the last 10 seconds.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Baloo 2 ExtraBold (titles), Nunito Bold / ExtraBold / Black (buttons, HUD numbers, body text) |
| Colours | #FFF7EC Cream (background), #FF7AA8 Bubblegum (Play button, hearts, highlights), #9D8CFF Lavender (other buttons, panels, progress bar), #FFD23F Sunny (stars, score, rewards), #2B2550 Ink (all text, outlines and icons) |
| Button style | Chunky and rounded (28 px corners), 9-sliced, 4 px Ink outline with a solid 8 px lip underneath for a soft 3D look; lighter with a yellow outline when selected; squashes and punches when clicked |
| Reference resolution | 1920 × 1080, Scale With Screen Size, Match 0.5 |

Contrast was checked: Ink text is 13.3:1 on cream, 5.8:1 on pink, 5.1:1 on lavender and 9.8:1 on yellow. White text is never used on pink or lavender (only 2.4–2.8:1), so every label is Ink.

## 6. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/   one script per class (ButtonPunch, TitleBreathing, MainMenu, SplashLoader)
  Art/UI/    buttons, panels, icons, backgrounds (UI_Bar_Fill.png)
  Fonts/     font files and TMP font assets
  Prefabs/   reusable UI pieces (e.g. a styled button)
  Audio/     music and sound effects
  Plugins/   DOTween (left where it installs itself)
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)
- `Settings/` (URP and input settings) and `TextMesh Pro/` were created by Unity and its packages.
- The Game scene is a placeholder for now; the gift box level comes in the next milestones.

## 7. Screen List

Update the Status column as you work.

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Title, tagline, loading bar | Main Menu (auto) | In Unity |
| 2 | Main Menu | Title, Play, Settings, Quit, best score | Game, Settings, Exit | In Unity |
| 3 | Settings | Master volume slider, music toggle, sound effects slider, quality dropdown, Back | Main Menu / Pause | Wireframed |
| 4 | Game HUD | Pause button, timer, hearts, sticker progress bar (14 / 30), score, rotate hint | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Result (ALL CLEAN! / TIME'S UP / TOO MANY RIPS), time left, stickers, score, 1–3 stars, Restart, Main Menu | Game, Main Menu | Wireframed |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 4 | Settings panel | Pop in + fade | Settings opened / closed | DOScale (OutBack), DOFade | Done |
| 5 | Sticker | Curls up, flies off and shrinks | Sticker peeled | DOLocalRotate, DOMove, DOScale | Planned |
| 6 | Progress bar + counter | Smooth fill + pop | Sticker peeled | DOFillAmount, DOPunchScale | Planned |
| 7 | Heart icon | Shakes, then breaks and fades | Sticker rips | DOShakeRotation, DOFade | Planned |
| 8 | Timer | Turns red + shakes | Last 10 seconds | DOColor, DOShakePosition | Planned |
| 9 | Win panel stars | Pop in one by one | Box is clean | DOScale (Sequence) | Planned |

## 9. Playtest

(Filled in class on 17 December.)

- Tester: [name]
- What confused them:
- What they liked:
- What I changed after the test:
