public interface IOrderService
{
    Task AddOrderAsync(Order order);
    Task<List<Order>> GetOrdersAsync();
    Task<Order> GetOrderByIdAsync(int id);
    Task DeleteOrderAsync(int id);
    Task<List<Order>> GetOrdersWithCustomersAsync();
    Task<decimal> GetTotalOrdersAmountAsync();
    Task<List<Order>> GetOrdersCountByCustomersAsync();
    Task<List<Order>> GetTop3CustomersByTotalAmountAsync(); 

}