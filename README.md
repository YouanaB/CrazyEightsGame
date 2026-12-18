# Crazy Eights Game 🃏

A console version of the classic Crazy Eights card game, built with C# and .NET 8. Play with friends on the same computer or against a computer-controlled bot.

## About the Project

I created this game for my Programming 2 project at John Abbott College in Winter 2025. The goal was to practice object-oriented programming by turning the rules of a real card game into working code.

It's for anyone who wants a quick game of Crazy Eights, and for anyone curious about how a card game can be organized into classes in C#.

## How to Play

1. Start a new game, choose 2 to 4 players, and decide whether to play against a bot.
2. On your turn, play a card that matches the suit or rank of the top card on the discard pile.
3. Eights are wild. When you play one, you choose the next suit.
4. If you have no playable card, draw one from the deck.
5. When you have one card left, say "Last Card". If you don't, you draw two penalty cards.
6. The round ends when a player has no cards left, and points are calculated from the cards the other players still hold.
7. The game tracks scores up to a target of 100 points.

## Features

- 2 to 4 players, with an optional bot opponent
- Standard 52-card deck with shuffled dealing
- Wild Eights with suit selection
- "Last Card" rule with a two-card penalty
- Round handling and score tracking
- Save a game to a file and load it later
- Card display with suit symbols and colours
- Input checks with helpful messages

### A Detail I'm Proud Of

The bot follows the same rules as a human player: it checks its hand for playable cards, draws when it has none, and chooses a suit after playing an Eight. To keep the game fair, it only has a 25% chance of remembering to say "Last Card". When it forgets, it draws the two penalty cards.

## Technologies Used

- C#
- .NET 8 console application

## Run the Project

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/YouanaB/CrazyEightsGame.git
cd CrazyEightsGame/CrazyEightsGame
dotnet run
```

You can also open `CrazyEightsGame/CrazyEightsGame.sln` in Visual Studio and run it from there.

## Project Structure

All the code is in the `CrazyEightsGame` folder.

| File | Purpose |
|---|---|
| `Program.cs` | Main menu and game flow |
| `GameRulesClass.cs` | Game setup, turns, rules, scoring, bot, and save/load |
| `CardClass.cs` | Card matching, scoring, and display |
| `DeckClass.cs` | Deck creation, shuffling, and drawing |
| `HandClass.cs` | Player's hand and playable cards |
| `PlayerClass.cs` | Player information and actions |
| `PlayerScoreStruct.cs` | Player score data |
| `SuitEnum.cs`, `RankEnum.cs`, `ColorEnum.cs` | Card suits, ranks, and colours |

## What I Learned

- How to divide a program into classes with clear responsibilities
- How to use enums and structs to represent game data
- How to manage turns, rules, and scores
- How to save and load data using files
- How to program an automated opponent
