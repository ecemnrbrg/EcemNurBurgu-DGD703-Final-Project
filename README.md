# Neon Garden

> A first-person parkour game where you run, double-jump and dash through a neon Japanese garden, from a small house to the great temple, before time runs out.

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1
**Figma board:** https://www.figma.com/design/O2POWZpNGIhIdVkoR8GrsT

## 1. Concept

Neon Garden is a short first-person parkour game set in a Japanese garden at night, lit by neon signs and paper lanterns. The player starts at a small house and must reach the great temple at the other end of the garden by running, double-jumping and dashing across rooftops, bridges and floating platforms. Glowing lanterns along the way give extra score. The goal is to reach the temple before the timer runs out, as fast as possible.

## 2. Core Mechanic

- **The player:** runs, jumps, double-jumps and dashes through the level in first person and collects lanterns on the way.
- **Win when:** the player reaches the temple gate at the end of the level before the timer reaches 0.
- **Lose when:** the timer reaches 0, or all 3 lives are lost (falling off the level costs a life and sends the player back to the last checkpoint).

## 3. Controls

| Key / Input | Action |
|---|---|
| W / A / S / D | Move |
| Mouse | Look around |
| Space | Jump (press again in the air to double jump) |
| Left Shift | Dash |
| ESC | Pause / Resume |
| Left mouse button | Click menu buttons |

## 4. UI Vision

- **What should the UI feel like?** Fast, sharp and neon: a dark night-time background with glowing pink and cyan accents. Menus feel calm and a little Japanese, while the in-game HUD stays small so the player can focus on movement.
- **Which games inspired the UI and what did I take from each?**
  - *Neon White*: a big run timer at the top and a ranked result screen at the end of the level.
  - *Ghostrunner*: a very small HUD that never blocks the view, and a quick restart after failing.
  - *Mirror's Edge Catalyst*: almost no HUD, with one strong accent colour guiding the player.
  - *Ghost of Tsushima*: calm Japanese-style menus and very little UI on screen during play.
  - *Hi-Fi Rush*: bold, bouncy buttons and numbers that react with energy (juice).
- **How does the UI help the player?** At a glance the player sees the time left (big timer, top centre), the lanterns collected (top left), the lives left (top right) and whether the dash is ready (bottom centre). The timer turns red and shakes in the last 10 seconds, so the player knows to hurry.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Zen Dots (titles), Rajdhani SemiBold / Bold (buttons, HUD numbers, body text) |
| Colours | #0D1026 Night Navy (background, panels), #FF4FA3 Sakura Pink (buttons, highlights, title), #2DE2E6 Neon Cyan (outlines, timer, selected state), #FFC857 Lantern Gold (score, lanterns), #F4F1EA Paper White (text) |
| Button style | Rounded (20 px), 9-sliced, 4 px Neon Cyan outline on navy; turns pink with a soft glow when selected; punches when clicked. Labels are all caps. |
| Reference resolution | 1920 × 1080, Scale With Screen Size, Match 0.5 |

Contrast was checked: white text on navy is 16.6:1 and navy text on pink is 6.2:1. White text is never placed on pink (only 2.7:1).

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
- The Game scene is a placeholder until the parkour level is moved into this project (before the 17 December playtest).

## 7. Screen List

Update the Status column as you work.

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo/title, tagline, loading bar | Main Menu (auto) | In Unity |
| 2 | Main Menu | Title, Play, Settings, Quit, best time | Game, Settings, Exit | In Unity |
| 3 | Settings | Master volume slider, music toggle, mouse sensitivity slider, quality dropdown, Back | Main Menu / Pause | Wireframed |
| 4 | Game HUD | Lanterns (score), timer, lives, dash meter, crosshair, Pause button | Pause, Game Over / Win | Wireframed |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 6 | Game Over / Win | Result, time, lanterns, best time, rank, Restart, Main Menu | Game, Main Menu | Wireframed |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 4 | Settings panel | Pop in + fade | Settings opened / closed | DOScale (OutBack), DOFade | Done |
| 5 | Score text | Pop | Lantern collected | DOPunchScale | Planned |
| 6 | Timer | Turns red + shakes | Last 10 seconds | DOColor, DOShakePosition | Planned |
| 7 | Game Over / Win panel | Scale in + fade | Run ends | DOScale, DOFade | Planned |

## 9. Playtest

(Filled in class on 17 December.)

- Tester: [name]
- What confused them:
- What they liked:
- What I changed after the test:
