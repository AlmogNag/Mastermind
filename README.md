# Mastermind (Console) — C#

A console implementation of the classic **Mastermind** / Bulls & Cows–style game: the computer picks a hidden 4-letter code from **A–H** (no repeats). You try to guess it within a limited number of attempts. Feedback after each guess uses **V** for a correct letter in the correct place and **X** for a correct letter in the wrong place.

## How it works

- **Entry point:** `Program.Main` creates and runs the game loop via `GameLogic`. :contentReference[oaicite:0]{index=0}  
- **Game loop & flow:** `GameLogic` asks for max guesses (4–10), generates the secret code, collects guesses, computes feedback, tracks history, and decides win/lose. :contentReference[oaicite:1]{index=1}  
- **UI & input rules:** `GameUI` renders the board, clears the console using `Ex02.ConsoleUtils.Screen.Clear()`, validates input, and handles replay. Input must be exactly 4 **unique** letters from **A–H**, or **Q** to quit. :contentReference[oaicite:2]{index=2}  
- **Rules & constants:** `GameConstants` defines the allowed letters (`ABCDEFGH`), expected length (`4`), and the win pattern (`VVVV`). :contentReference[oaicite:3]{index=3}  
- **Secret & guesses:** `Pin` holds a guess/secret; `GenerateTargetPin()` builds a 4-letter, non-repeating code from A–H. :contentReference[oaicite:4]{index=4}  
- **Feedback:** `Result` compares guess vs. secret and produces a string like `VVX` (all V’s means a win). :contentReference[oaicite:5]{index=5}

## Gameplay

1. Choose the number of attempts (4–10). :contentReference[oaicite:6]{index=6}  
2. Enter a guess, e.g., `ABCD`. It must be **4 unique letters** from **A–H**; otherwise the UI prompts again. You can enter `Q` to quit. :contentReference[oaicite:7]{index=7}  
3. After each guess, you’ll see:
   - **V** for each letter that’s correct and in the correct position.
   - **X** for each letter that exists in the code but is in the wrong position. :contentReference[oaicite:8]{index=8}  
4. Win when feedback is `VVVV`. Lose when you run out of attempts. :contentReference[oaicite:9]{index=9}

## File structure

Program.cs // Entry point (creates GameLogic)
GameLogic.cs // Main game loop and orchestration
GameUI.cs // Console UI, input validation, board rendering
GameConstants.cs // Allowed letters, lengths, formatting, win mask
Pin.cs // Guess/secret representation & secret generation
Result.cs // Guess vs. secret comparison → V/X string
Ex02.ConsoleUtils.dll // Console utils (used for Screen.Clear)

## Run:
Mastermind.exe
GameUI references Ex02.ConsoleUtils.Screen.Clear(), so the DLL must be present and referenced at compile/run time.

## Example round (abbreviated)
Enter number of guesses (4–10):
6

|=========|=======|
| Pins:   | Result: |
|=========|=======|
| # # # # |         |
|=========|=======|
| A B C D | V X     |
|=========|=======|


## Notes

* The secret is uniformly random without repeated letters (sampling without replacement). 

* Feedback never double-counts letters: exact matches are marked first, then misplaced letters, each used at most once. 


## Roadmap

* Add difficulty modes (length 5–6, larger alphabet).
* Persist statistics (wins, average guesses).
* Add automated tests for Result and input validation.
