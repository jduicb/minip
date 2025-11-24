namespace DalApi;

using DO;

/// <summary>
/// Defines DAL-only CRUD access for order records with no business logic or validations.
/// </summary>
public interface IOrder : ICrud<Order>
{
}
