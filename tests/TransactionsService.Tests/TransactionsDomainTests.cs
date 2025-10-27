using TransactionsService.Models;
using Xunit;

public class TransactionsDomainTests
{
    [Fact]
    public void Debit_ShouldBeNegativeMultiplier()
    {
        Assert.Equal(-1, (int)TransactionType.Debit);
    }

    [Fact]
    public void Credit_ShouldBePositiveMultiplier()
    {
        Assert.Equal(1, (int)TransactionType.Credit);
    }
}
