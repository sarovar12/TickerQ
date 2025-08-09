using TickerQ.Utilities.Base;
using TickerQImplement.Service;

namespace TickerQImplement.JobService;

public class DailyPortfolioJob(IPortfolioService portfolioService)
{
    [TickerFunction(functionName: nameof(DailyPortfolioJob), cronExpression: "30 15 * * *")]
    public void DailyPortfolioCheckerJob(CancellationToken cancellationToken)
    {
        portfolioService.CheckPortfolioAsync(cancellationToken);
    }
}