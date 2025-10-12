namespace TheGameOfNimByBaker.Models
{
    /// <summary>
    /// Represents error information for display in the error view.
    /// Typically used to show request details when an error occurs.
    ///
    /// @author Jacob Baker
    /// @version Fall 2025
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for the current request.
        /// Used to trace and correlate errors with specific HTTP requests.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the RequestId should be displayed.
        /// Returns <c>true</c> if the RequestId is not null or empty.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
