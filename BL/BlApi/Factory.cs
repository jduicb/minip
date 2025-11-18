namespace BlApi;

/// <summary>
/// Factory class for creating and accessing the Business Logic layer instance.
/// Provides a singleton instance of the BL implementation.
/// </summary>
public static class Factory
{
    /// <summary>
    /// Gets the singleton instance of the Business Logic layer.
    /// Returns a new instance of the BL implementation on each access.
    /// </summary>
    public static IBl Get => new BlImplementation.Bl();
}
