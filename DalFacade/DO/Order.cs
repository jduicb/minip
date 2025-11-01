

namespace DO;

public record Order
{
    int Id;
    enum OrderType;
    string ?OrderDescription;
    string OrderAddress;
    double Latitude;
    double Longitude;
    string CustomerName;
    string CustomerPhone;


}
