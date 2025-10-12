namespace TheGameOfNimByBaker.Models
{
    /// <summary>
    /// Manages the storage and retrieval of NimGame objects
    /// within the user's current HTTP session.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class NimSession
    {
        /// <summary>
        /// The session key used to store and retrieve the NimGame instance.
        /// </summary>
        private const string GameKey = "nimGame";

        /// <summary>
        /// The current HTTP session used for storing game data.
        /// </summary>
        private ISession session { get; set; }

        /// <summary>
        /// Initializes a new instance of the NimGame class 
        /// using the provided <see cref="ISession"/> object.
        /// </summary>
        /// <param name="session">The current user's HTTP session.</param>
        public NimSession(ISession session) => this.session = session;

        /// <summary>
        /// Saves the provided NimGame object to the current session.
        /// </summary>
        /// <param name="game">The game instance to store in session.</param>
        public void SetGame(NimGame game)
        {
            session.SetObject(GameKey, game);
        }

        /// <summary>
        /// Retrieves the NimGame object from the session.
        /// If no game is found, a new NimGame instance is created and returned.
        /// </summary>
        /// <returns>The current or newly initialized NimGame.</returns>
        public NimGame GetGame()
        {
            NimGame game = session.GetObject<NimGame>(GameKey);
            return game ?? new NimGame();
        }

        /// <summary>
        /// Removes the current NimGame data from the session,
        /// effectively resetting the game state.
        /// </summary>
        public void RemoveGame()
        {
            session.Remove(GameKey);
        }
    }
}
