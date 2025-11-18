using BlApi;

namespace BlImplementation;

/// <summary>
/// Main business logic facade implementation.
/// Provides unified access to all business logic operations for the presentation layer.
/// </summary>
internal class Bl : IBl
{
    /// <summary>
    /// Gets the courier service interface for courier management operations.
    /// </summary>
    public ICourier Courier { get; } = new CourierImplementation();

    /// <summary>
    /// Gets the order service interface for order and delivery operations.
    /// </summary>
    public IOrder Order { get; } = new OrderImplementation();

    /// <summary>
    /// Gets the admin service interface for system configuration and maintenance.
    /// </summary>
    public IAdmin Admin { get; } = new AdminImplementation();
}
