namespace BotManager.Runtime.Tests;

[TestClass]
public class UInt64Tests
{
    [TestMethod]
    public async Task TestUInt64()
    {
        var result = await TestHelper.RunAsync(""" {"$UInt64": 10} """);
        Assert.IsInstanceOfType<ulong>(result);
        Assert.AreEqual((ulong)10, result);
    }
}