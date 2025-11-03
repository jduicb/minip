

namespace Dal;
using DalApi;
using DO;
/// <summary>
/// Provides access to configuration values backed by in-memory storage.
/// </summary>
internal class ConfigImplementation : IConfig
{
    public DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }
    public int MaxRange
    {
        get => Config.MaxRange;
        set => Config.MaxRange = value;
    }
    //...
    /// <summary>
    /// Resets all configuration values to their initial defaults.
    /// </summary>
    public void Reset()
    {
        Config.Reset();
    }
}

