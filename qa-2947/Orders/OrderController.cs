namespace Shop.Orders;

public class OrderController
{
    private readonly IOrderStore _orders;

    public OrderController(IOrderStore orders) => _orders = orders;

    public void Delete(Guid id)
    {
        var order = _orders.Get(id);
        order.Cancel();
        _orders.Save(order);
    }
}
