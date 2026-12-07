<h1>
  <img src="preview.png" width="72" align="middle" alt="Kana Memory icon">
  Kana Memory
</h1>

A memory card game for learning Japanese kana: match Romaji, Hiragana and Katakana pairs on a board that grows from 8 to 36 cards.<br>
Unity · C# · Android · **Retired**, previously published on Google Play as a test app

## Overview

Kana Memory is a classic flip-and-match game built to train reading Hiragana and Katakana. Every card hides a character, and its partner is the same sound in another writing system. You pick which two systems to pair, choose a difficulty and try to clear the board in as few guesses as possible. Your best result is remembered per difficulty and per pairing.

The app ran on Google Play for about two years as a test project. I took it down because the constant updates required by changing Google policies were not worth the maintenance for a small side project. The source is kept here as a record of the project.

![The main menu with the pair selection and difficulty slider](preview1.png)

*The menu: choose which two writing systems to pair, set the difficulty with the slider and start.*

![A Romaji and Hiragana board on medium difficulty](preview2.png)

*Romaji and Hiragana on medium: sixteen cards, with one matched pair already cleared from the board.*

![A Hiragana and Katakana board on the highest difficulty](preview3.png)

*Hiragana and Katakana on the highest difficulty: thirty-six cards.*

![A board of twenty-four cards](preview4.png)

*A board of twenty-four cards.*

## Features

- **Three pairings.** Romaji with Hiragana, Romaji with Katakana, and Hiragana with Katakana
- **Five difficulties.** Very Easy to Extreme, with 8, 12, 16, 24 and 36 cards
- **Highscores.** The fewest guesses are stored separately for every combination of difficulty and pairing, and can be reset
- **Win screen.** Shows how many guesses you needed and whether it is a new highscore
- **Random boards.** Each game draws a fresh selection of characters and shuffles them

## How it works

The game is four small scripts and two scenes, a menu and the game board.

### Menu

`MenuManagement` stores the choices in Unity's `PlayerPrefs` and loads the game scene. The three buttons write the names of two sprite sheets (`romaji`, `hiragana` or `katakana`) as the pair, and the difficulty slider writes an index from 0 to 4 and shows its label.

### Building the board

`AddButton` reads the difficulty index, looks up the card count in `{ 8, 12, 16, 24, 36 }` and instantiates that many card buttons into a grid layout, naming each one with its index.

### Dealing the cards

`GameController` loads the two chosen sprite sheets with `Resources.LoadAll<Sprite>`. For a board of N cards it draws N / 2 distinct random indices. For each index it adds the character from the first sheet and the character with the same index from the second sheet, so the two cards of a pair are the same sound in two writing systems. The deck is then shuffled with a Fisher-Yates style shuffle.

### Playing

Cards are identified by their position. A click reveals the card, and the second click of a turn starts a coroutine that waits for a short moment so you can see both cards. Two cards match when the last two characters of their sprite names are equal, which is the shared index of the sprite sheets. A match fades both cards out and checks whether the board is finished. A mismatch flips both cards face down again. Each second pick increments the guess counter.

```csharp
firstguesscard = gameCards[firstguessindex].name.Substring(gameCards[firstguessindex].name.Length - 2);
secondguesscard = gameCards[secondguessindex].name.Substring(gameCards[secondguessindex].name.Length - 2);
```

### Highscores

The best score is a `PlayerPrefs` integer whose key combines the difficulty and the two sprite sheet names, so every combination has its own record. A value of 999999 means that no game has been finished yet for that combination. When the last pair is found, a lower guess count replaces the record and the win panel shows "New Highscore!".

### Advertising

The retired Google Play version showed a smart banner at the bottom of the board through the Google Mobile Ads Unity plugin, started from `Ads.cs`. The plugin, its Android libraries and the ad unit it used are not part of this repository.

## Opening the project

The project was made with Unity 2019.2.1f1, so open it with that version or a close one in Unity Hub. Newer versions can upgrade it, but the old package versions may need updating.

Because the Google Mobile Ads plugin is not included, `GameController` and `Ads` will show compile errors for the `GoogleMobileAds` namespace. To run the game without ads, delete `Ads.cs`, remove the `using GoogleMobileAds.Api;` line and the `MobileAds.Initialize` call in `GameController`, and remove the `Ads` component from the scene.

## Tech stack

- Unity 2019.2.1f1 and C#
- Unity UI (uGUI) with a grid layout, sprite sheets loaded from `Resources`, and an animation controller for the win screen
- `PlayerPrefs` for settings and highscores
- Google Mobile Ads Unity plugin for the banner ad (not included)
- Font: Varela Round (SIL Open Font License)

---

Copyright (c) 2026 TheAlmightyLootius. All rights reserved.