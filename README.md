# Peel Party

> My game is about peeling stickers off a gift box.

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1
**Figma board:** https://www.figma.com/design/O2POWZpNGIhIdVkoR8GrsT

## 1. Concept

My game is Peel Party. In the middle of the screen there is a gift box. The box is full of stickers and the stickers are on top of each other. You turn the box and peel the stickers one by one. But you can only peel the sticker on the top. If you pull a sticker that is under another sticker, it rips. There is only one level.

## 2. Core Mechanic

- **The player:** turns the box and peels the stickers with the mouse.
- **Win when:** you peel all 30 stickers in 2 minutes.
- **Lose when:** the time is over or 3 stickers rip (you have 3 hearts).

## 3. Controls

| Key / Input | Action |
|---|---|
| Mouse drag on a sticker | Peel the sticker |
| A / D | Turn the box left / right |
| W / S | Turn the box up / down |
| ESC | Pause |

## 4. UI Vision

- **Feel:** I want the UI to be cute, colorful and bouncy. I use pastel colors and big round buttons.
- **Inspirations:**
  - *Remove Sticker 3D:* I took the sticker bar and the round pastel buttons.
  - *Royal Match:* I took the bouncy buttons and the stars on the win screen.
  - *Monument Valley:* I took the idea of one object in the middle and the pastel colors.
  - *A Little to the Left:* I took the calm and simple menus.
  - *Unpacking:* I took the small sounds and animations for every action.
- **How the UI helps the player:** the bar at the top shows how many stickers are left. The timer and the hearts are on the top left. The score is on the top right. Stickers under another sticker look the same as the others, because finding the sticker on top is the puzzle. Only the tutorial will show a hint.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Sniglet (titles), Nunito (buttons and text). The Main Menu title is a sticker: Sniglet letters with a dark outline, a white sticker border and a soft shadow |
| Colours | #FFF7EC cream (panels), #FF7AA8 pink (hearts), #9D8CFF lavender (panels), #FFD23F yellow (stars, score), #F2495C red and #1DB58F green (Christmas theme), #2B2550 dark blue (text). The title and the Main Menu buttons use these colours and change with the menu theme |
| Backgrounds | Soft pastel colour gradients with white polka dots. Every sticker colour has its own gradient: Christmas (rose and mint), pink (pink, lilac and peach), lavender (baby blue, lavender and pink), yellow (butter, peach and lime) |
| Button style | A 3D key on a frame (9-sliced). When you press the button, the key sinks into the frame. Play is the one big main button, How to Play and Settings are smaller buttons under it, the Sticker Book and Quit are square icon buttons (a book and a power sign) in the top corners, and every button has a soft shadow |
| Menu themes | Every background colour has its own theme. Cream: red Play, green buttons (Christmas). Pink: lavender Play, pink buttons. Lavender: yellow Play, lavender buttons. Yellow: pink Play, yellow buttons. The Play button always has the colour that stands out most from the background, so it is the first thing you see |
| Reference resolution | 1920 × 1080, Match 0.5 |

I use dark blue for all the text, because white text is hard to read on pink and lavender.

The fonts are from Google Fonts (SIL Open Font License). The license files are in `Assets/Fonts`.

## 6. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/
  Art/UI/
  Art/Stickers/  Little stickers for the menu backgrounds
  Fonts/     Sniglet, Nunito
  Prefabs/
  Audio/
  Plugins/   DOTween
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)
- The Game scene is empty for now. I will add the gift box later.

## 7. Screen List

Update the Status column as you work.

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Pink polka dot sticker background, logo, tagline, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, one big Play button, How to Play and Settings buttons under it, the Sticker Book and Quit as icon buttons in the top corners, the floating gift box, a background you can peel | Level Select, Settings, How to Play, Sticker Book | Done |
| 3 | Level Select | Level 1 (Christmas Box), 5 locked levels with "Coming soon", Back | Game, Main Menu | Done |
| 4 | Settings | Volume slider, music toggle, quality dropdown, Back | Main Menu / Pause | Done |
| 5 | Game HUD | Timer, hearts, sticker bar, score, Pause button | Pause, Game Over / Win | Wireframed |
| 6 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Wireframed |
| 7 | Game Over / Win | Result, stars, score, Restart, Main Menu | Game, Main Menu | Wireframed |
| 8 | How to Play | Four steps with pictures (how to peel, only the top sticker, hearts and time, how to win), a "Made by" line, Back | Main Menu | Done |
| 9 | Sticker Book | All 36 stickers in four rows (the ones you don't have yet are dark shapes), a counter, a hint, Back | Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | All buttons | The key sinks into its frame with a click sound, then springs back up | Press / release | DOAnchorPos | Done |
| 3 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 4 | Splash logo | Scales up and fades in | Scene start | DOScale, DOFade | Done |
| 5 | Splash bar | Fills, then the bar and the logo punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 6 | Splash screen | Fades into the first sticker of the Main Menu (the Christmas one), then the Main Menu opens | Bar is full | DOFade | Done |
| 7 | Settings, How to Play and Sticker Book panels | Pop in and fade in, close faster | Open / close | DOScale, DOFade | Done |
| 8 | Music checkmark | Pops in | Music turned on | DOScale | Done |
| 9 | Level cards | Pop in one by one | Level select opens | DOScale + SetDelay | Done |
| 10 | Locked level card | Shakes | Click | DOShakeRotation | Done |
| 11 | Main Menu background | The background is a big polka dot sticker with a soft colour gradient, a white border and a lifted, rolled corner. Click the corner and the sticker peels off, and a new colour comes out. Every colour has its own little stickers with soft shadows (Christmas stickers on the first one) | Click on the corner | DOTween.To | Done |
| 12 | Main Menu theme | Every page has its own title and button colours. The title and the buttons are on the page, so they peel off with it, and the next page already shows them in its own colours | Click on the corner | DOTween.To | Done |
| 13 | Gift box | Floats up and down, its shadow gets a little smaller when it goes up, and sparkles twinkle around it | Always (loop) | DOAnchorPosY, DOScale, Sequence | Done |
| 14 | Sticker Book | The stickers pop in one by one. Stickers you don't have yet are dark shapes. When you peel a menu page, its stickers go into the book | Open the book / peel a page | DOScale | Done |
| 15 | Sticker | Flies off and gets smaller | Sticker peeled | DOMove, DOScale | Planned |
| 16 | Sticker bar | Fills up | Sticker peeled | DOFillAmount | Planned |
| 17 | Heart | Shakes and disappears | Sticker rips | DOShakeRotation, DOFade | Planned |
| 18 | Win stars | Pop in one by one | Win | DOScale | Planned |

## 9. Playtest

I tested the game in class on 17 December.

- Testers: Nazlıcan Kanoğlu, Belensu Sanin, Ömer Efe Harbili and Esmanur Papakçı
- What confused them: Nazlıcan said that the buttons and the game logo did not look like a part of the page, because the sticker went behind them when you peeled it. The other testers agreed with her.
- What they liked: All of them liked the game in general.
- What I changed after the test: I put the title and the buttons on the page. Now, when you peel the page, they peel off with it, and the next page already has its own title and buttons in its own colours. The floating gift box stays above the pages.
