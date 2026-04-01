using Dapper;
using Infrastructure.Data;

public class OrderService:IOrderService
{
    ApplicationDBcontext context=new();
    public async Task AddOrderAsync(Order order)
    {
        using var conn =context.Connect();
        var query="insert into orders (CustomerId,amount, createdAt) values(@CustomerId, @Amount, @CreatedAt)";
        await conn.ExecuteAsync(query,order);
       
    }
       public async Task DeleteOrderAsync(int id)
    {
        using var conn =context.Connect();
        var query="delete from orders where OrderId=@id";
        await conn.ExecuteAsync(query,new{id});        
    }


    public async Task<Order> GetOrderByIdAsync(int id)
    {
        using var conn=context.Connect();
        var query="Select * from orders where OrderId=@id";
        var order = await conn.QueryFirstOrDefaultAsync<Order>(query,new {id});
        if (order==null)
        {
            throw new Exception($"Order with id {id} not founded");
        }
        return order;
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        using var conn=context.Connect();
        var query="select * from orders";
        var orders=await conn.QueryAsync<Order>(query);
        return orders.ToList();
    }

    public async Task<List<Order>> GetOrdersWithCustomersAsync()
    {
    using var conn = context.Connect();
    var query = @"SELECT o.id AS OrderId,o.customer_id AS CustomerId,c.fullname AS CustomerName,o.amount AS Amount,o.created_at AS CreatedAt
        FROM orders o
        JOIN customers c ON o.customer_id = c.id
        ORDER BY o.id";
    var orders = await conn.QueryAsync<Order>(query);
    return orders.ToList();
    }

    public async Task<decimal> GetTotalOrdersAmountAsync()
    {
        using var conn=context.Connect();
        var query="SELECT SUM(amount) FROM orders";
        return await conn.ExecuteScalarAsync<decimal>(query);
    }
    public async Task<List<Order>> GetOrdersCountByCustomersAsync()
{
    using var conn = context.Connect();

    var query = @"
        SELECT 
            c.fullname AS CustomerName,
            COUNT(o.id) AS OrdersCount
        FROM customers c
        LEFT JOIN orders o ON c.id = o.customer_id
        GROUP BY c.fullname
        ORDER BY c.fullname";

    var result = await conn.QueryAsync<Order>(query);
    return result.ToList();
}

    public async Task<List<Order>> GetTop3CustomersByTotalAmountAsync()
    {
    using var conn = context.Connect();

    var query = @"
        SELECT 
            c.fullname AS CustomerName,
            SUM(o.amount) AS TotalAmount
        FROM customers c
        JOIN orders o ON c.id = o.customer_id
        GROUP BY c.fullname
        ORDER BY TotalAmount DESC
        LIMIT 3";

    var result = await conn.QueryAsync<Order>(query);
    return result.ToList();
    }
}