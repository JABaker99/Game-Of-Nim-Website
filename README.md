# Game Of Nim Arcade 

Baker Nim Arcade is an ASP.NET Core web application that brings the classic mathematical game of Nim into a retro arcade experience. Players compete against a computer-controlled opponent while the backend manages game logic, turn progression, and win/loss conditions, with session-based persistence allowing games to resume seamlessly.

## Game Overview
Nim is a turn-based strategy game where players remove objects from piles. The player who takes the last object wins (or loses, depending on the rule set). In this implementation, the user plays against a computer opponent that makes randomized but valid moves.

## Features
- Play the classic Game of Nim against a computer opponent
- Backend-controlled game logic and turn handling
- Randomized computer moves for unpredictable gameplay
- Session-based game state persistence
- Resume an in-progress game after reopening the site
- Retro arcade-style UI with neon colors and controller-inspired design
- Clear win and loss detection

## Technical Overview
- **Framework:** ASP.NET Core
- **Language:** C#
- **Architecture:** MVC
- **State Management:** ASP.NET Session State
- **Frontend Style:** Retro / arcade-inspired neon UI

## Session Persistence
The application uses session storage to track:
- Current pile sizes
- Active player turn
- Game state (in progress, win, loss)

If the user refreshes or revisits the site, the game resumes exactly where it was left off.

## 🕹 Gameplay Flow
1. Player removes objects from a selected pile
2. Backend validates the move
3. Computer makes a randomized legal move
4. Session state updates automatically
5. Game continues until a win or loss condition is met

## Design Philosophy
This project intentionally blends classic computer science concepts with a retro arcade aesthetic. Neon colors, bold UI elements, and controller-inspired visuals are used to make a traditionally mathematical game feel engaging and playful.
