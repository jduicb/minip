using System;
using System.Runtime.CompilerServices;

namespace Dal
{
    internal static class Config
    {
        // (.2a) base config file name (without .xml)
        // Use the same base name as the existing configuration file (data-config.xml).
        internal const string s_config_data = "data-config";
        private static string DataConfigFile => s_config_data + ".xml";

        // (.2b) entity XML files
        internal const string s_couriers_xml = "couriers.xml";
        internal const string s_orders_xml = "orders.xml";
        internal const string s_deliveries_xml = "deliveries.xml";

        // counters initial values
        internal const int StartOrderId = 1;
        internal const int StartDeliveryId = 1;
        internal const int StartCourierId = 1;

        // (.3) running IDs: get = read+increase+save, set = save only
        internal static int NextOrderId
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextOrderId");
        }

        internal static int NextDeliveryId
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextDeliveryId");
        }

        internal static int NextCourierId
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextCourierId");
        }

        // (.4) non-counter configuration properties (XML-backed)

        // General clock
        internal static DateTime Clock
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigDateVal(DataConfigFile, "Clock");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigDateVal(DataConfigFile, "Clock", value);
        }

        // Manager credentials
        internal static int ManagerId
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                int id = XMLTools.GetConfigIntVal(DataConfigFile, "ManagerId");
                // If ManagerId is 0 or invalid, reset to default
                if (id == 0)
                {
                    id = 123456789;
                    XMLTools.SetConfigIntVal(DataConfigFile, "ManagerId", id);
                }
                return id;
            }
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigIntVal(DataConfigFile, "ManagerId", value);
        }

        internal static string ManagerPassword
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigStringVal(DataConfigFile, "ManagerPassword");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigStringVal(DataConfigFile, "ManagerPassword", value);
        }

        // Company location (nullable)
        internal static string? CompanyAddress
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigNullableStringVal(DataConfigFile, "CompanyAddress");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigNullableStringVal(DataConfigFile, "CompanyAddress", value);
        }

        internal static double? Latitude
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "Latitude");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "Latitude", value);
        }

        internal static double? Longitude
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "Longitude");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "Longitude", value);
        }

        internal static double? MaxDeliveryDistance
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "MaxDeliveryDistance");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "MaxDeliveryDistance", value);
        }

        // Average speeds (km/h)
        internal static double AvgSpeedCar
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedCar");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedCar", value);
        }

        internal static double AvgSpeedBike
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedBike");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedBike", value);
        }

        internal static double AvgSpeedBicycle
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedBicycle");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedBicycle", value);
        }

        internal static double AvgSpeedOnFoot
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedOnFoot");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedOnFoot", value);
        }

        // Time windows (use "hh:mm:ss" in XML)
        internal static TimeSpan OrderTakingTime
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "OrderTakingTime");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "OrderTakingTime", value);
        }

        internal static TimeSpan RiskRange
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "RiskRange");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "RiskRange", value);
        }

        internal static TimeSpan Inactivity
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "Inactivity");
            [MethodImpl(MethodImplOptions.Synchronized)]
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "Inactivity", value);
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        internal static void Reset()
        {
            // counters
            XMLTools.SetConfigIntVal(DataConfigFile, "NextOrderId", StartOrderId);
            XMLTools.SetConfigIntVal(DataConfigFile, "NextDeliveryId", StartDeliveryId);
            XMLTools.SetConfigIntVal(DataConfigFile, "NextCourierId", StartCourierId);

            // general defaults
            Clock = DateTime.Now;

            ManagerId = 123456789;
            ManagerPassword = "admin123";

            CompanyAddress = "Dizengoff St 50, Tel Aviv";
            Latitude = 32.0853;
            Longitude = 34.7818;

            MaxDeliveryDistance = 50;

            AvgSpeedCar = 50.0;
            AvgSpeedBike = 30.0;
            AvgSpeedBicycle = 15.0;
            AvgSpeedOnFoot = 5.0;
            
            OrderTakingTime = TimeSpan.FromHours(24);
            RiskRange = TimeSpan.FromHours(6);
            Inactivity = TimeSpan.FromDays(7);
        }
    }
}
