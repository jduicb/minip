
namespace DalApi;

/// <summary>
/// Defines access to DAL configuration values with no business logic.
/// </summary>
public interface IConfig
{
    /// <summary>
    /// Gets or sets the DAL clock used for technical scheduling.
    /// </summary>
    DateTime Clock { get; set; }

    /// <summary>
    /// Gets or sets the DAL maximum operational range value.
    /// </summary>
    int MaxRange { get; set; }

    /// <summary>
    /// Resets configuration values to their initial DAL defaults.
    /// </summary>
    void Reset();
}
