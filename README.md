# Big Puzzle

A 2D jigsaw puzzle game for Windows, made in Unity with C#.

<!-- Screenshot: save an image as docs/screenshot.png, then replace the line below with:
![A puzzle in progress](docs/screenshot.png) -->
*Screenshot to be added.*

## What it does

You pick a difficulty, and the game cuts a photo into pieces and scatters them across the screen. Drag each piece to its place on the board. When the last piece is in, you see a win screen and can go back to the menu.

This is a playable demo, not a finished game. It has one photo, and the pieces are rectangles rather than interlocking shapes.

## Features

- Three difficulty levels: 24, 96, or 216 pieces
- Pieces snap into place when dropped close to the right spot, then lock
- A faint guide image on the board shows where pieces go
- The piece grid, border, and camera view are calculated from the photo's size and the piece count
- Main menu and win screen

## Built with

- Unity 6 (6000.0.40f1) with the Universal Render Pipeline (2D)
- C#
- TextMeshPro for on-screen text

## How to run it

1. Install Unity Hub and Unity version 6000.0.40f1.
2. Clone or download this repository.
3. In Unity Hub, choose **Add project from disk** and select the folder.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

The game code is in `Assets/Scripts`. Most of it is in `PuzzleSetup.cs`, which builds the puzzle, and `PieceInput.cs`, which handles dragging and snapping.

## Credits

Photos by a photographer friend, used with permission.
