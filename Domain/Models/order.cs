using System.Xml.Schema;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName {get;set;}=null!;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
     public int OrdersCount { get; set; }
    public decimal TotalAmount { get; set; }
    
}