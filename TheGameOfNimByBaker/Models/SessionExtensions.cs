using System.Text.Json;

namespace TheGameOfNimByBaker.Models
{
    /// <summary>
    /// Provides extension methods for storing and retrieving complex objects
    /// in an ISession using JSON serialization.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public static class SessionExtensions
    {
        /// <summary>
        /// Serializes and stores an object in the session as a JSON string.
        /// </summary>
        /// <typeparam name="NimGames">The type of the object being stored.</typeparam>
        /// <param name="session">The current HTTP session instance.</param>
        /// <param name="key">The session key under which the object will be stored.</param>
        /// <param name="value">The object to serialize and store.</param>
        public static void SetObject<NimGames>(this ISession session, string key, NimGames value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        /// <summary>
        /// Retrieves and deserializes an object from the session.
        /// </summary>
        /// <typeparam name="NimGames">The type of the object to retrieve.</typeparam>
        /// <param name="session">The current HTTP session instance.</param>
        /// <param name="key">The session key where the object is stored.</param>
        /// <returns>
        /// The deserialized object of type <typeparamref name="NimGames"/> if found;
        /// otherwise, the default value for that type.
        /// </returns>
        public static NimGames? GetObject<NimGames>(this ISession session, string key)
        {
            String? json = session.GetString(key);
            if (string.IsNullOrEmpty(json))
            {
                return default(NimGames);
            }
            else
            {
                return JsonSerializer.Deserialize<NimGames>(json);
            }
        }
    }
}
