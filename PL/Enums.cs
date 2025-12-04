using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace PL;

/// <summary>
/// Collection of DeliveryType enum values for binding to ComboBox
/// Provides all possible delivery types from BO.DeliveryType
/// </summary>
internal class DeliveryTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.DeliveryType> s_enums =
        (Enum.GetValues(typeof(BO.DeliveryType)) as IEnumerable<BO.DeliveryType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Collection of OrderType enum values for binding to ComboBox
/// Provides all possible order types from BO.OrderType
/// </summary>
internal class OrderTypeCollection : IEnumerable
{
    static readonly IEnumerable<BO.OrderType> s_enums =
        (Enum.GetValues(typeof(BO.OrderType)) as IEnumerable<BO.OrderType>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Collection of OrderStatus enum values for binding to ComboBox
/// Provides all possible order statuses from BO.OrderStatus
/// </summary>
internal class OrderStatusCollection : IEnumerable
{
    static readonly IEnumerable<BO.OrderStatus> s_enums =
        (Enum.GetValues(typeof(BO.OrderStatus)) as IEnumerable<BO.OrderStatus>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Collection of ScheduleStatus enum values for binding to ComboBox
/// Provides all possible schedule statuses from BO.ScheduleStatus
/// </summary>
internal class ScheduleStatusCollection : IEnumerable
{
    static readonly IEnumerable<BO.ScheduleStatus> s_enums =
        (Enum.GetValues(typeof(BO.ScheduleStatus)) as IEnumerable<BO.ScheduleStatus>)!;

    public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
}

/// <summary>
/// Collection of courier filter options (All/Active/Inactive)
/// Custom collection for courier filtering needs
/// </summary>
internal class CourierStatusCollection : IEnumerable
{
    static readonly IEnumerable<string> s_statuses = new List<string>
    {
        "???",              // All
        "?????? ????",      // Active only
        "?? ?????? ????"   // Inactive only
    };

    public IEnumerator GetEnumerator() => s_statuses.GetEnumerator();
}
