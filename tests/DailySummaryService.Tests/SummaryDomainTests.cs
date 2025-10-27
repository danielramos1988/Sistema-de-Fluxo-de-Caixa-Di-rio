using DailySummaryService.Models;
using Xunit;

public class SummaryDomainTests
{
    [Fact]
    public void NewSummary_Defaults()
    {
        var s = new DailySummary { Date = DateOnly.FromDateTime(DateTime.UtcNow), Total = 0m, TransactionsCount = 0 };
        Assert.True(s.Id != Guid.Empty);
        Assert.True(s.UpdatedAt <= DateTime.UtcNow);
    }
}
