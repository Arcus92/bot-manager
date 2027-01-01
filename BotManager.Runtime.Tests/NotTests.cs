namespace BotManager.Runtime.Tests;

[TestClass]
public class NotTests
{
    [TestMethod]
    public async Task TestNotIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Not": false} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestNotIsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Not": true} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsFalse((bool?)result);
    }
}