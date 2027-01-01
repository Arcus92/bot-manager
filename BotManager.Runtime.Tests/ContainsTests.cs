namespace BotManager.Runtime.Tests;

[TestClass]
public class ContainsTests
{
    [TestMethod]
    public async Task TestContainsStringIsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Contains": {"Value": "test", "In": "This is a test"}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsStringStrictCasingIsTrue()
    {
        var result =
            await TestHelper.RunAsync(
                """ {"$Contains": {"Value": "Test", "In": "This is a test", "IgnoreCase": true}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsStringIsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Contains": {"Value": "hello", "In": "This is a test"}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsListIn32IsTrue()
    {
        var result = await TestHelper.RunAsync(""" {"$Contains": {"Value": 10, "In": [1, 10, 100]}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsListIn32IsFalse()
    {
        var result = await TestHelper.RunAsync(""" {"$Contains": {"Value": 20, "In": [1, 10, 100]}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsFalse((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsListStringIsTrue()
    {
        var result =
            await TestHelper.RunAsync(""" {"$Contains": {"Value": "test", "In": ["This", "is", "a", "test"]}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsListStringIgnoreCaseIsTrue()
    {
        var result =
            await TestHelper.RunAsync(
                """ {"$Contains": {"Value": "Test", "In": ["This", "is", "a", "test"], "IgnoreCase": true}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsTrue((bool?)result);
    }

    [TestMethod]
    public async Task TestContainsListStringIsFalse()
    {
        var result =
            await TestHelper.RunAsync(""" {"$Contains": {"Value": "Test", "In": ["This", "is", "a", "test"]}} """);
        Assert.IsInstanceOfType(result, typeof(bool));
        Assert.IsFalse((bool?)result);
    }
}