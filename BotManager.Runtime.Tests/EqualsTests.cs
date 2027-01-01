namespace BotManager.Runtime.Tests;

[TestClass]
public class EqualsTests
{
    [TestMethod]
    public async Task TestEqualsInt32IsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Equals": {"A": 10, "B": 10}} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestEqualsInt32IsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Equals": {"A": 10, "B": 1}} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestEqualsStringIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Equals": {"A": "Test", "B": "Test"}} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestEqualsStringIsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Equals": {"A": "test", "B": "Test"}} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestEqualsStringIgnoreCaseIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Equals": {"A": "test", "B": "Test", "IgnoreCase": true}} """);
        Assert.IsInstanceOfType<bool>(result);
        Assert.IsTrue((bool?)result);
    }
}