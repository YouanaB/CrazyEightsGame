# Crazy Eights Game

A C# console-based implementation of the classic Crazy Eights card game, built with .NET 8.

## About the project

This project brings the familiar Crazy Eights card game to the console. Players take turns playing cards that match the current suit or rank. Eights act as wild cards, allowing the player to choose the next suit. The game tracks rounds and scores until a player reaches the target score.

## Features

- Supports 2–4 players.
- Optional computer-controlled opponent.
- Standard 52-card deck with shuffled dealing.
- Card matching by suit or rank, with Eights as wild cards.
- Console card display with suit symbols and color formatting.
- Player turns, drawing, round handling, and score tracking.
- “Last Card” announcement rule and penalty handling.
- Save and load support for game sessions.

## Technologies

- C#
- .NET 8
- .NET Console Application

## Run the project

1. Install the .NET 8 SDK.
2. Clone or download this repository.
3. Open a terminal in the project directory.
4. Run:

   ```bash
   dotnet run
   ```

Alternatively, open `CrazyEightsGame.sln` in Visual Studio and run the project.

## Project structure

- `Program.cs` – application entry point and main game flow.
- `CardClass.cs` – card representation, matching, scoring, and console display.
- `DeckClass.cs` – deck creation, shuffling, drawing, and card management.
- `HandClass.cs` – player hand management and playable-card selection.
- `PlayerClass.cs` – player information and actions.
- `GameRulesClass.cs` – game setup, turns, rules, scoring, bot behavior, and save/load operations.
- `SuitEnum.cs`, `RankEnum.cs`, `ColorEnum.cs` – card-related enumerations.
- `PlayerScoreStruct.cs` – player score data structure.

## Notes

This repository contains the project source and solution files. Visual Studio caches, build output, local history, saved game data, and the original course testing workbook are intentionally excluded. The game source logic has been preserved; only personal identifying information was removed from the `Program.cs` header and startup output.
