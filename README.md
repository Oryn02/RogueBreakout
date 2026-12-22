# Rogue Breakout

A Breakout game with random tough bricks, built with .NET MAUI (.NET 10) for Windows and Android.

## How to play
- Move the mouse (or drag your finger on Android) to move the paddle
- Break every brick to finish the level
- Miss the ball and you lose a life. Lose them all and it's game over

## Features
- Endless levels, each with one more row of bricks and a faster ball
- Silver bricks that take two hits, placed at random from level 2
- The angle of the bounce depends on where the ball hits the paddle
- Animated score that counts up and pops when you break a brick
- Bricks resize to fit the screen
- Pause and resume
- High score and settings saved between games
- Settings: starting lives, ball speed and paddle width
- Choose your own picture for the ball
- Combos: every brick you break without touching the paddle is worth more
- Level select with your best score on each level

## How to run
1. Open the solution in Visual Studio with the .NET MAUI workload installed
2. Pick Windows Machine or an Android emulator
3. Press Run

## How the code is organised
- **GameState** holds the data for the current game
- **GameDrawable** draws it
- **MainPage** runs the game loop and handles input
- **Ball, Paddle, Brick** are the game objects, built on GameObject and RectangleObject
- **SaveData, SaveService** save and load a JSON file
- **SettingsPage, SettingsViewModel** are the settings, using data binding

## Future ideas
See IDEAS.md for the full roguelike plan, including upgrades, boss floors and power-ups.

Built for the Cross-Platform Application Development module, ATU Galway.