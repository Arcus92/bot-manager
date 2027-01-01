namespace BotManager.Runtime.Tests;

[TestClass]
public class AndTests
{
    [TestMethod]
    public async Task TestAndIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$And": [true, true]} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestAndIsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$And": [true, false]} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestEmptyAndIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$And": []} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }
}