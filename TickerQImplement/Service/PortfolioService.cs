using Microsoft.EntityFrameworkCore;
using TickerQImplement.Data;

namespace TickerQImplement.Service;


public interface IPortfolioService
{
    Task CheckPortfolioAsync(CancellationToken cancellationToken = default);
}

public class PortfolioService(ApplicationDbContext dbContext) : IPortfolioService
{
    public async Task CheckPortfolioAsync(CancellationToken cancellationToken = default)
    {
        var userStocks = await dbContext.UserStocks
            .Include(us => us.User)
            .Include(us => us.Stock)
            .ToListAsync(cancellationToken);

        if (userStocks.Count == 0)
        {
            Console.WriteLine("No user stock data found.");
            return;
        }

        foreach (var us in userStocks)
        {
            Console.WriteLine($"User: {us.User.Name} - Stock: {us.Stock.Name} - Bought Price: {us.BoughtPrice} - Quantity: {us.Quantity}");
        }

        // TODO: Add scraping and calculation logic here in next steps
    }
}