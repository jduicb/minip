

namespace Dal;

static internal class Config
{
     int NextOrderId;
    int NextDeliveryId;
    DateTime Clock;
    int MangerId;
    string MangerPassword;
    string? companyAddress;
    Double? Latitude;
    Double? Longitude;
    double? MaxDeliveryDistance;
    double AvgSpeedCar;
    double AvgSpeedBike;
    double AvgSpeedBicycle;
    double  AvgSpeedOnFoot;
    TimeSpan OrderTakingTime;
    TimeSpan RiskRange;
    TimeSpan inactivity;

}
