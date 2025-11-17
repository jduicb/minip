namespace BlApi;

/// <summary>
/// Main business logic facade interface aggregating all service interfaces.
/// Provides unified access to all business logic operations for the presentation layer.
/// </summary>
public interface IBl
{
    /// <summary>
    /// Gets the courier service interface for courier management operations.
    /// </summary>
    ICourier Courier { get; }

    /// <summary>
    /// Gets the order service interface for order and delivery operations.
    /// </summary>
    IOrder Order { get; }

    /// <summary>
    /// Gets the admin service interface for system configuration and maintenance.
    /// </summary>
    IAdmin Admin { get; }
}
