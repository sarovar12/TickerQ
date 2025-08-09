namespace TickerQImplement.Entities;

public class UserStock
{
    public long Id { get; set; }
    public decimal BoughtPrice { get; set; }
    public decimal Quantity { get; set; }
    public DateTime CreatedDate { get; set; }
    
    public long StockId { get; set; }
    public virtual Stock Stock { get; set; }
    
    public long UserId { get; set; }
    public virtual User User { get; set; }

    
}

public class Stock
{
    public long Id { get; set; }
    public string Name { get; set; }
    public int StockIdentifierNumber { get; set; }
    public string StockUrl {get; private set;} 
    
    public ICollection<UserStock> UserStocks { get; set; } = new List<UserStock>();
    
}