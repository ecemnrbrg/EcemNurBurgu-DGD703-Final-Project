# Peel Party

> My game is about peeling stickers off a gift box.

**Name:** Ecem Nur Burgu · **Student No:** 240404055 · **GitHub:** [ecemnrbrg](https://github.com/ecemnrbrg)
**Unity version:** 6000.6.7f1
**Figma board:** https://www.figma.com/design/O2POWZpNGIhIdVkoR8GrsT
**Gameplay video:** `Video/Ecem-Nur-Burgu-Gameplay.mp4`

## 1. Concept

My game is Peel Party. In the middle of the screen there is a gift box. The box is full of stickers and the stickers are on top of each other. A ribbon keeps the box closed: first you pull the bow and the ribbon falls off. Then you turn the box and peel the stickers one by one. But you can only peel the sticker on the top. If you pull a sticker that is under another sticker, it rips. There is only one level.

## 2. Core Mechanic

- **The player:** opens the ribbon, turns the box and peels the stickers with the mouse.
- **Win when:** you peel all 30 stickers in 2 minutes. The time starts when the bow is open.
- **Lose when:** the time is over or 3 stickers rip (you have 3 hearts).
- **Stars:** 3 stars if no sticker rips, 2 stars after one rip, 1 star after two rips.
- **On top or under?** A sticker is under another one when at least 3% of it is covered. The game reads the sticker pictures for this, so the rule is the same as what you see.

## 3. Controls

| Key / Input | Action |
|---|---|
| Mouse drag on the bow (or a click) | Open the ribbon at the start of the level |
| Mouse drag on a sticker (or a click) | Peel the sticker all the way off: it bends and rolls back while you pull |
| Mouse drag next to the box (or right mouse drag) | Turn the box every way. It keeps turning a little after you let go |
| Mouse wheel | Zoom in / out |
| A / D (or the arrow keys) | Turn the box left / right |
| W / S (or the arrow keys) | Turn the box up / down |
| R | Put the box and the zoom back to the start |
| ESC | Pause / Resume |

## 4. UI Vision

- **Feel:** I want the UI to be cute, colorful and bouncy. I use pastel colors and big round buttons.
- **Inspirations:**
  - *Remove Sticker 3D:* I took the sticker bar and the round pastel buttons.
  - *Royal Match:* I took the bouncy buttons and the stars on the win screen.
  - *Monument Valley:* I took the idea of one object in the middle and the pastel colors.
  - *A Little to the Left:* I took the calm and simple menus.
  - *Unpacking:* I took the small sounds and animations for every action.
- **How the UI helps the player:** the bar at the top shows how many stickers you peeled. The hearts are on the top left, and the timer and the Pause button are on the top right. Stickers under another sticker look the same as the others, because finding the sticker on top is the puzzle. The How to Play panel explains the rules.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Sniglet (titles), Nunito (buttons and text). The Main Menu title is a sticker: Sniglet letters with a dark outline, a white sticker border and a soft shadow |
| Colours | #FFF7EC cream (panels), #FF7AA8 pink (hearts), #9D8CFF lavender (panels), #FFD23F yellow (stars, score), #F2495C red and #1DB58F green (Christmas theme), #2B2550 dark blue (text). The title and the Main Menu buttons use these colours and change with the menu theme |
| Backgrounds | Soft pastel colour gradients with white polka dots. Every sticker colour has its own gradient: Christmas (rose and mint), pink (pink, lilac and peach), lavender (baby blue, lavender and pink), yellow (butter, peach and lime). Level 1 has its own picture: a soft pastel Christmas room with a tree, a window with snow and a fireplace. It is a bit blurry and lighter than the box, so you always look at the box first. The box is green with white dots and its lid is plain red |
| Button style | A 3D key in a frame (9-sliced): the frame is the same shape as the key with an even border around it. When you press the button, the key sinks into the frame. Play is the one big main button, How to Play and Settings are smaller buttons under it, the Sticker Book and Quit are square icon buttons (a book and a power sign) in the top corners, and every button has a soft shadow |
| Button rules | Every button has the same 3 layers (frame, key, front) in one colour and is 9-sliced for its height, so the borders are the same thickness on every button. The key always sinks 16 sprite pixels, and the label is always dark and about 44% of the button height (44 on the 100 px buttons, 36 on the small Quality buttons; only Play is bigger). Square icon buttons (Sticker Book, Quit, Pause, page arrows) follow the same rules |
| Screen sizes | All 3 canvases use Scale With Screen Size at 1920x1080 with the Expand mode: the whole 1920x1080 design is always on the screen, and on other screen shapes the extra space is added around it (the backgrounds and the menu page stretch to fill it, corner buttons stay in the corners). I checked every element of every screen with a layout script on 16:9, 16:10, 4:3, 21:9, a 19.5:9 phone and 1280x720: nothing leaves the screen and no text is wider than its box |
| Menu themes | Every background colour has its own theme. Cream: red Play, green buttons (Christmas). Pink: lavender Play, pink buttons. Lavender: yellow Play, lavender buttons. Yellow: pink Play, yellow buttons. The Play button always has the colour that stands out most from the background, so it is the first thing you see |
| Panels and controls | Every panel (Settings, How to Play, Sticker Book, Pause, Win / Lose) is a sticker with a white border and a dark outline, and its title sits on a ribbon across the top edge. In the Main Menu the panels take the colour of the page: red with a green ribbon on the Christmas page, pink with a lavender ribbon, lavender with a pink ribbon, and yellow with a pink ribbon. The Back button and the full part of the Settings sliders change colour too (the sliders take the ribbon colour), so they never melt into the panel. Level 1 is a Christmas level, so its Pause, Settings and Win / Lose panels are red with a green ribbon, the buttons on them are green and yellow, and the sliders are green. The polka dots inside are a tiled layer, so they stay round at every panel size. The Settings sliders are in the same sticker style. I made these pictures with Nano Banana (Gemini) on a green background, then cut them out and 9-sliced them for Unity |
| Reference resolution | 1920 × 1080, Scale With Screen Size, Expand |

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
  Shaders/   The sticker shader (the front shows the picture, the back is white paper)
  Prefabs/
  Audio/
  Plugins/   DOTween
Video/       Ecem-Nur-Burgu-Gameplay.mp4
```

- Scenes in Build order: 0 Splash · 1 MainMenu · 2 Game
- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Play.png`, `PauseMenu.cs`)
- The Game scene has Level 1. The `StickerBox` script builds the gift box and puts 30 stickers on it, every side with its own layout. The `GiftRibbon` script makes the ribbon and the bow, and the `PeelGame` script has the rules, the HUD, the Pause panel and the result panel. Every sticker you peel also goes into the Sticker Book.

## 7. Screen List

Update the Status column as you work.

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Polka dot sticker background, PEEL PARTY as nine letter stickers, tagline, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Title, one big Play button, How to Play and Settings buttons under it, the Sticker Book and Quit as icon buttons in the top corners, a floating object in the page's theme (a Christmas tree, a strawberry, a planet or a beach ball), a background you can peel | Level Select, Settings, How to Play, Sticker Book | Done |
| 3 | Level Select | A polka dot page in the colour of the Main Menu theme, Level 1 (Christmas Box: open from the start, but its box is only a plain pink shape until you have played it once), 5 locked levels with "Coming soon": every level is a new object covered in stickers (planned: 2 laptop, 3 suitcase, 4 skateboard, 5 guitar, 6 water bottle, things people really put stickers on). The locked cards only show the plain purple shape of the object with a white lock on it, so you can guess but not see it, Back | Game, Main Menu | Done |
| 4 | Settings | Music and Sounds sliders, Quality as two buttons (Mobile / PC, the one in use is pink), Back | Main Menu | Done |
| 5 | Game HUD | The gift box with 30 stickers and a ribbon in a Christmas room, hearts, the sticker bar with a counter, the timer, the Pause button | Pause, Game Over / Win | Done |
| 6 | Pause | How many stickers and how much time are left, Resume, Settings (Music and Sounds sliders and Quality, so you can change the music while you play), Restart, Main Menu | Game, Main Menu | Done |
| 7 | Game Over / Win | YOU WIN!, TIME'S UP! or OUT OF HEARTS!, up to 3 stars, the time left or the stickers you peeled, Restart, Main Menu | Game, Main Menu | Done |
| 8 | How to Play | Five steps with pictures, written on a lined cream paper sheet so the dark text is easy to read: how to open the ribbon and peel; how to turn and zoom the box (W A S D, the arrow keys or dragging, the mouse wheel, R to put it back, with a W A S D key picture); only the top sticker; hearts and time; how to win. A "Made by" line, Back | Main Menu | Done |
| 9 | Sticker Book | A dark see-through layer over the menu and an album with one page for every theme (Christmas, Sweet, Magic, Summer). The left side shows the theme's name, its big sticker and how many of its 9 stickers you have; the right side has a place for each sticker (a sticker you don't have yet is a faint shape). Arrow buttons turn the page, Back. You only get a sticker by peeling it in a level, so for now only the Christmas page can be filled | Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

At least 5 different effects across the project.

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | All buttons | The key sinks into its frame with a click sound, then springs back up | Press / release | DOAnchorPos | Done |
| 3 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 4 | Splash logo | Scales up and fades in | Scene start | DOScale, DOFade | Done |
| 4b | Splash colours | While the bar fills, the page goes from pink to lavender, yellow and then Christmas (the colour of the first Main Menu page). The new colour comes in from the left with a soft edge, and the nine letters of PEEL PARTY hop one after the other like a wave: they crouch, jump, tilt, land with a squash, and their colour flows round the colour wheel into the new one while they are in the air. Eight small stickers of the theme sit around the page: they spin away from left to right with the colour, and the stickers of the new theme pop in | Bar is filling | Sequence, DOAnchorPosY, DOScale, DOLocalRotate, DOTween.To (hue blend), a soft wipe mesh effect (UISoftWipe) | Done |
| 5 | Splash bar | Fills, then the bar and the logo punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 6 | Splash screen | Fades into the first sticker of the Main Menu (the Christmas one), then the Main Menu opens | Bar is full | DOFade | Done |
| 7 | Settings, How to Play and Sticker Book panels | Pop in and fade in, close faster | Open / close | DOScale, DOFade | Done |
| 8 | Music checkmark | Pops in | Music turned on | DOScale | Done |
| 9 | Level cards | Pop in one by one | Level select opens | DOScale + SetDelay | Done |
| 9b | Level 1 box | The first time you come back to Select Level after playing Level 1, the real box pops and wiggles out of its plain shape | Level 1 played for the first time | DOPunchScale, DOPunchRotation | Done |
| 10 | Locked level card | Shakes | Click | DOShakeRotation | Done |
| 11 | Main Menu background | The background is a big polka dot sticker with a soft colour gradient, a white border and a lifted, rolled corner. Click the corner and the sticker peels off, and a new colour comes out. Every colour has its own little stickers with soft shadows (Christmas stickers on the first one) | Click on the corner | DOTween.To | Done |
| 12 | Main Menu theme | Every page has its own title and button colours. The title and the buttons are on the page, so they peel off with it, and the next page already shows them in its own colours | Click on the corner | DOTween.To | Done |
| 13 | Gift box | Floats up and down, its shadow gets a little smaller when it goes up, and sparkles twinkle around it | Always (loop) | DOAnchorPosY, DOScale, Sequence | Done |
| 14 | Sticker Book | The page turns like a real book: it lifts from the spine with the old stickers still on it (the new page is already under it), gets narrower, a little taller and darker while it stands up, and comes down on the other side showing the new title. A soft shadow follows its edge on the page under it, and the big sticker bounces when the page lands. The stickers pop in when the book opens | Open the book / turn a page | Sequence, DOTween.To (page bend), DOPunchScale, DOScale | Done |
| 15 | Sticker | While you pull it, the sticker bends and rolls back like a real sticker, and you see its white back and a soft shadow under it. Every sticker bends a little differently. It peels all the way off the box: if you let go after a third, it peels the rest by itself, and a click peels all of it by itself. Then it comes free, gets smaller and flies to the sticker bar, every time in another way: it spins, flips over like a coin, flutters like a leaf, or rolls up like a little scroll first. A peel sound plays, a little higher or lower every time. If you let go too early, it sticks back | Pull / sticker peeled | Mesh bend, Sequence, DOMove, DOJump, DOScale, DOLocalRotate, DOPunchRotation, DOTween.To | Done |
| 16 | Sticker bar | Fills up when the sticker arrives, and the Santa icon punches | Sticker peeled | DOFillAmount, DOPunchScale | Done |
| 17 | Heart | Shakes, gets smaller and fades. The sticker lifts a tiny bit, shakes and flashes red, and the box shakes a little | Sticker rips | DOShakeRotation, DOScale, DOFade, DOTween.To, DOShakePosition | Done |
| 18 | Win stars | Pop in one by one | Win | DOScale + SetDelay | Done |
| 19 | Start banners | "PULL THE BOW!" pops in and breathes under the box. When the ribbon opens, "PEEL ALL THE STICKERS!" pops in, waits and fades out | Level starts / ribbon opens | Sequence, DOScale, DOFade | Done |
| 20 | Timer | Turns red and jumps every second | Last 10 seconds | DOPunchScale | Done |
| 21 | Pause and result panels | The dark background fades in and the card pops | Pause, win or lose | DOFade, DOScale | Done |
| 22 | Gift box | Keeps turning a little and slows down after you let go, the zoom is smooth, and R turns it back to the start | Turn / mouse wheel / R | DOLocalRotateQuaternion | Done |
| 23 | Music | The menus play the menu music. When Level 1 starts, it fades into a slow Christmas waltz on a music box, and it fades back when you go to the menu | Scene changes | Coroutine (volume fade) | Done |
| 24 | Ribbon | The bow breathes a little. When you pull it, its loops get smaller and its ends get longer, and it jumps back if you let go too early. When it is open, the four bands open like a flower and fall down. If you touch a sticker first, the bow wiggles | Pull / click the bow | DOTween.To, DOScale, DOMove, DOPunchRotation, Sequence | Done |

## 9. Playtest

I tested the game in class on 17 December.

- Testers: Nazlıcan Kanoğlu, Belensu Sanin, Ömer Efe Harbili and Esmanur Papakçı
- What confused them: Nazlıcan said that the buttons and the game logo did not look like a part of the page, because the sticker went behind them when you peeled it. The other testers agreed with her.
- What they liked: All of them liked the game in general.
- What I changed after the test: I put the title and the buttons on the page. Now, when you peel the page, they peel off with it, and the next page already has its own title and buttons in its own colours. Later I put the floating object on the page too, and every colour got its own object: a Christmas tree (Christmas), a strawberry (pink), a planet (lavender) and a beach ball (yellow).

## 10. AI Use

I directed the UI of this game. I decided the theme, the screens, the colours and the feel, chose between different versions of the buttons, panels, animations and backgrounds, and tested every screen. AI tools helped me to build it, and after that I worked on the UI in the Unity Editor myself and changed what did not look or work right.

What the AI tools helped with:

- **Claude (Anthropic):**
  - helped with the scripts: it wrote the C# code and the sticker shader from my requests
  - helped to build the UI: it set up and changed the screens in the Unity scenes with my directions
  - helped with the visuals: it drew the gradients, the Christmas room, the ribbon, the title sticker, the icons, the shapes of the locked levels and the Sticker Book with code
  - made the music and the sounds with code
  - helped me with this README and with the Figma board (the layout, the Style Guide, the Screen Flow, the Moodboard and the cover)
- **Google Gemini (Nano Banana):** made the pictures of the stickers, the gift box in the menu, the panel, ribbon and slider art, and the wireframe drawing on my Figma board. Claude helped me write some of the prompts and cut the pictures into sprites.

## 11. Credits & Licences

| What | Made by | Link | Licence |
|---|---|---|---|
| Sniglet (font) | Haley Fiege and others | https://fonts.google.com/specimen/Sniglet | SIL Open Font License 1.1 (`Assets/Fonts/Sniglet_OFL.txt`) |
| Nunito (font) | Vernon Adams and others | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 (`Assets/Fonts/Nunito_OFL.txt`) |
| DOTween (plugin) | Demigiant | https://dotween.demigiant.com | https://dotween.demigiant.com/license.php |
| TextMesh Pro, Universal RP, Input System | Unity Technologies | https://unity.com | Unity Companion License |
| TimGM6mb (the instruments in the game music) | Tim Brechbill | https://packages.debian.org/sid/timgm6mb-soundfont | GPL-2 |
| Stickers, gift box, panel, ribbon and slider pictures | Google Gemini, with my prompts | https://gemini.google.com | AI-generated, see AI Use |
| Other art, music and sounds | Claude, with my directions | https://claude.ai | AI-generated, see AI Use |
| Pictures on the Figma moodboard (only references, not in the game) | Monument Valley (ustwo games), A Little to the Left (Max Inferno), Unpacking (Witch Beam), Royal Match (Dream Games), Remove Sticker 3D | Steam pages, lazyweb.com | They belong to their owners |
| Laptop photo on the Figma moodboard | Melissa Keizer | https://unsplash.com/photos/white-and-red-heart-and-flowers-stickers-Rh9gGrrwfJs | Unsplash License |
