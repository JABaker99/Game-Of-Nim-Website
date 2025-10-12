using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TheGameOfNimByBaker.Models;

namespace TheGameOfNimByBaker.Controllers
{
    /// <summary>
    /// This class manages the main flow of the Nim Game.
    /// It handles rendering the game view, processing player turns, and resetting the game session.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Handles GET requests to the home page.
        /// Initializes or retrieves the current Nim game from session data and displays it.
        /// </summary>
        /// <returns>The game view displaying the current game state.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            NimSession session = new NimSession(HttpContext.Session);
            NimGame game = session.GetGame();

            session.SetGame(game);
            return View(game);
        }

        /// <summary>
        /// Handles POST requests when the player takes their turn.
        /// Updates the game state based on the player's move, 
        /// triggers the computer's turn (if the game is not over), 
        /// and saves the updated state in the session.
        /// </summary>
        /// <param name="itemsTaken">The number of items the player chose to take.</param>
        /// <returns>A redirect to the Index Page action to refresh the game view.</returns>
        [HttpPost]
        public IActionResult TakeTurn(int itemsTaken)
        {
            NimSession session = new NimSession(HttpContext.Session);
            NimGame game = session.GetGame();

            game.PlayerTake(itemsTaken);
            if (!game.IsGameOver)
            {
                game.ComputerTake();
            }
            session.SetGame(game);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Handles POST requests to reset the game.
        /// Clears the current game session and redirects to start a new game.
        /// </summary>
        /// <returns>A redirect to the Index Page action to initialize a new game.</returns>
        [HttpPost]
        public IActionResult Reset()
        {
            NimSession session = new NimSession(HttpContext.Session);
            session.RemoveGame();
            return RedirectToAction("Index");
        }
    }
}
