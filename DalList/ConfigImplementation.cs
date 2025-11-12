namespace Dal;

using System;
using DalApi;

/// <summary>
/// Provides DAL-only access to configuration values with no business logic or validations.
/// </summary>
internal class ConfigImplementation : IConfig
{
    /// <summary>
    /// Gets or sets the DAL clock stored in configuration.
    /// </summary>
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    /// <summary>
    /// Gets or sets the DAL maximum range stored in configuration.
    /// </summary>
    public int MaxRange
    {
        get => Config.MaxRange;
        set => Config.MaxRange = value;
    }

    /// <summary>
    /// Resets configuration values to their DAL defaults with no business logic or validations.
    /// </summary>
    public void Reset()
    {
        Config.Reset();
    }
}
