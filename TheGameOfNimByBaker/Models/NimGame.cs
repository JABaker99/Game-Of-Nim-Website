namespace TheGameOfNimByBaker.Models
{
    /// <summary>
    /// Represents the core logic of the Nim game, including player and computer turns, 
    /// game state tracking, and win/loss conditions.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class NimGame
    {
        /// <summary>
        /// A shared random instance used for computer move selection.
        /// </summary>
        private static readonly Random random = new Random();

        /// <summary>
        /// Gets or sets the number of items remaining in the pile.
        /// </summary>
        public int Remaining { get; set; }

        /// <summary>
        /// Gets or sets the message to display to the player,
        /// describing the outcome or next action in the game.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the game is over.
        /// </summary>
        public bool IsGameOver { get; set; }

        /// <summary>
        /// Initializes a new instance of the NimGame class
        /// with the default starting conditions (7 items remaining).
        /// </summary>
        public NimGame()
        {
            Remaining = 7;
            Message = "Your turn!";
            IsGameOver = false;
        }

        /// <summary>
        /// Processes the player's move, validates the input, updates the remaining count,
        /// and checks for win/loss conditions.
        /// </summary>
        /// <param name="items">The number of items the player chooses to take (1–3).</param>
        public void PlayerTake(int items)
        {
            if (IsGameOver) return;

            if (items < 1 || items > 3 || items > Remaining)
            {
                Message = "Invalid move!";
                return;
            }

            Remaining -= items;

            if (Remaining == 0)
            {
                Message = "You took the last item. You lose!";
                IsGameOver = true;
            }
            else
            {
                Message = $"You took {items}. Computer's turn...";
            }
        }

        /// <summary>
        /// Executes the computer's move by randomly taking between 1 and 3 items
        /// (but never taking the last item unless forced). Updates the game message
        /// and determines if the player has won.
        /// </summary>
        public void ComputerTake()
        {
            if (IsGameOver) return;

            if (Remaining > 1)
            {
                int maxTake = Math.Min(3, Remaining - 1);
                int computerTake = random.Next(1, maxTake + 1);
                Remaining -= computerTake;

                if (Remaining == 1)
                {
                    Message = $"Computer took {computerTake}. Only 1 item left!";
                }
                else
                {
                    Message = $"Computer took {computerTake}. There are {Remaining} remaining.";
                }
            }
            else
            {
                Remaining = 0;
                Message = "Computer had to take the last item. You win!";
                IsGameOver = true;
            }
        }
    }
}
