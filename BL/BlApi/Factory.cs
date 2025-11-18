namespace BlApi;

/// <summary>
/// Factory class for creating Business Logic layer instances.
/// Implements the Simple Factory pattern to provide BL implementation instances.
/// </summary>
public static class Factory
{
    /// <summary>
    /// Gets a new instance of the Business Logic layer.
    /// Returns a new instance of the BL implementation on each access.
    /// This follows the Simple Factory pattern as specified in Stage 4 requirements.
    /// </summary>
    public static IBl Get => new BlImplementation.Bl();
}
