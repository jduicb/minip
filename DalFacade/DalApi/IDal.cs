
/*
 * File Name: IDal.cs
 * Project: dotNet5786_minip
 * Description: Declares the DAL facade interface that aggregates access to the
 *              domain entity CRUD services and configuration utilities.
 * Author: Yossi Yossi
 * Creation Date: 03/11/2025
 */

namespace DalApi;

/// <summary>
/// Aggregates the data access layer services exposed to the application.
/// </summary>
/// <remarks>
/// Responsible for coordinating access to configuration settings and entity
/// repositories required by the application.
/// </remarks>
public interface IDal
{
    IConfig Config { get; }
    ICrud<DO.Courier> Courier { get; }
    ICrud<DO.Delivery> Delivery { get; }
    ICrud<DO.Order> Order { get; }

    /// <summary>
    /// Clears all persisted data and restores default configuration values.
    /// </summary>
    void ResetDB();
}
