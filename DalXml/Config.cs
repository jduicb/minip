namespace Dal;

internal static class Config
{
    internal const string s_data_config_xml = "data-config.xml";

    internal const int StartOrderId = 1;
    internal const int StartDeliveryId = 1;
    internal const int StartCourierId = 1;

    internal static int NextOrderId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextOrderId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextOrderId", value);
    }

    internal static int NextDeliveryId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextDeliveryId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextDeliveryId", value);
    }

    internal static int NextCourierId
    {
        get => XMLTools.GetAndIncreaseConfigIntVal(s_data_config_xml, "NextCourierId");
        private set => XMLTools.SetConfigIntVal(s_data_config_xml, "NextCourierId", value);
    }

    internal static void Reset()
    {
        NextOrderId = StartOrderId;
        NextDeliveryId = StartDeliveryId;
        NextCourierId = StartCourierId;
    }
}
