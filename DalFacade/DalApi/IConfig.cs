
namespace DalApi;

/// <summary>
/// Provides configuration values for the data layer.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the simulated system clock.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// Gets or sets the maximum operational range.
    /// </summary>
    int MaxRange { get; set; }
    //...

    /// <summary>
    /// Resets all configuration values to their initial defaults.
    /// </summary>
    void Reset();
}
