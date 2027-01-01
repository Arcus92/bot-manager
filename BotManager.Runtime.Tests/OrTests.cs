namespace BotManager.Runtime.Tests;

[TestClass]
public class OrTests
{
    [TestMethod]
    public async Task TestOrIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Or": [true, false]} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestOrIsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Or": [false, false]} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestEmptyOrIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Or": []} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }
}