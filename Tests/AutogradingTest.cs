namespace Tests;

using knightmoves;
using Xunit;

public class AutogradingTest
{
    [Fact]
    public void Should_Return_All_Tasks_When_The_FindAll_Method_Is_Called()
    {
        var repository = new TaskRepository();
        var tasks = repository.FindAll();
        Assert.Equal(8, tasks.Count());
    }
}