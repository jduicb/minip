namespace DalApi;

/// <summary>
/// Defines DAL-only access to configuration values for technical defaults with no business logic or validations.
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
    /// Resets configuration values to their initial DAL defaults with no business logic or validations.
    /// </summary>
    void Reset();
}
