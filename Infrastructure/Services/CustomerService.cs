using Dapper;
using Domain.Models;
using Infrastructure.Data;

public class CustomerService : ICustomerService
{
    ApplicationDBcontext context=new();

    public async Task AddCustomerAsync(Customer customer)
    {
        using var conn=context.Connect();
        var query="insert into customers (Fullname) values(@fullname)";
        await conn.ExecuteAsync(query,customer);
    }
   
    public async Task DeleteCustomerAsync(int id)
    {
        using var conn=context.Connect();
        var query="delete from customers where Id = @id";
        await conn.ExecuteAsync(query, new {id});
    }

    public async Task<Customer> GetCustomerByIdAsync(int id)
    {
        using var conn=context.Connect();
        var query="Select * from customers where Id = @id";
        var customer= await conn.QueryFirstAsync<Customer>(query,new{id});
        if (customer==null)
        {
            throw new Exception($"Customer with id {id} not founded");
        }
        return customer;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        using var conn=context.Connect();
        var query="SElect * from customers";
        var customers=await conn.QueryAsync<Customer>(query);
        return customers.ToList();
    }

}