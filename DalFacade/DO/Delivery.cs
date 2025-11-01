namespace DO;

public record Delivery
{

    int Id;
    int OrderId;
    int CourierId;
    Enum TypeOfDelivery;
    DateTime TimeStartOfDelivery;
    double Distance;
    Enum StatusOfTheEndDelivery;
    DateTime TimeEndOfDelivery;


}
