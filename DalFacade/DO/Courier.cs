

namespace DO;
public record Courier
{
    int Id;
    string FullName;
    string PhoneNumber;
    string email;
    string Password;
    bool Active;
    double ?MaxDistance;
    enum typeOfVehicle;
    DateTime startToWork;
    }
