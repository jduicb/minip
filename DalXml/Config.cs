using System;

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
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextOrderId");
            private set => XMLTools.SetConfigIntVal(DataConfigFile, "NextOrderId", value);
        }

        internal static int NextDeliveryId
        {
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextDeliveryId");
            private set => XMLTools.SetConfigIntVal(DataConfigFile, "NextDeliveryId", value);
        }

        internal static int NextCourierId
        {
            get => XMLTools.GetAndIncreaseConfigIntVal(DataConfigFile, "NextCourierId");
            private set => XMLTools.SetConfigIntVal(DataConfigFile, "NextCourierId", value);
        }

        // (.4) non-counter configuration properties (XML-backed)

        // General clock
        internal static DateTime Clock
        {
            get => XMLTools.GetConfigDateVal(DataConfigFile, "Clock");
            set => XMLTools.SetConfigDateVal(DataConfigFile, "Clock", value);
        }

        // Manager credentials
        internal static int ManagerId
        {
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
            set => XMLTools.SetConfigIntVal(DataConfigFile, "ManagerId", value);
        }

        internal static string ManagerPassword
        {
            get => XMLTools.GetConfigStringVal(DataConfigFile, "ManagerPassword");
            set => XMLTools.SetConfigStringVal(DataConfigFile, "ManagerPassword", value);
        }

        // Company location (nullable)
        internal static string? CompanyAddress
        {
            get => XMLTools.GetConfigNullableStringVal(DataConfigFile, "CompanyAddress");
            set => XMLTools.SetConfigNullableStringVal(DataConfigFile, "CompanyAddress", value);
        }

        internal static double? Latitude
        {
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "Latitude");
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "Latitude", value);
        }

        internal static double? Longitude
        {
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "Longitude");
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "Longitude", value);
        }

        internal static double? MaxDeliveryDistance
        {
            get => XMLTools.GetConfigNullableDoubleVal(DataConfigFile, "MaxDeliveryDistance");
            set => XMLTools.SetConfigNullableDoubleVal(DataConfigFile, "MaxDeliveryDistance", value);
        }

        // Average speeds (km/h)
        internal static double AvgSpeedCar
        {
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedCar");
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedCar", value);
        }

        internal static double AvgSpeedBike
        {
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedBike");
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedBike", value);
        }

        internal static double AvgSpeedBicycle
        {
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedBicycle");
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedBicycle", value);
        }

        internal static double AvgSpeedOnFoot
        {
            get => XMLTools.GetConfigDoubleVal(DataConfigFile, "AvgSpeedOnFoot");
            set => XMLTools.SetConfigDoubleVal(DataConfigFile, "AvgSpeedOnFoot", value);
        }

        // Time windows (use "hh:mm:ss" in XML)
        internal static TimeSpan OrderTakingTime
        {
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "OrderTakingTime");
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "OrderTakingTime", value);
        }

        internal static TimeSpan RiskRange
        {
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "RiskRange");
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "RiskRange", value);
        }

        internal static TimeSpan Inactivity
        {
            get => XMLTools.GetConfigTimeSpanVal(DataConfigFile, "Inactivity");
            set => XMLTools.SetConfigTimeSpanVal(DataConfigFile, "Inactivity", value);
        }

        internal static void Reset()
        {
            // counters
            NextOrderId = StartOrderId;
            NextDeliveryId = StartDeliveryId;
            NextCourierId = StartCourierId;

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
