using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.UnitTests.AlertRuleTests;

[TestClass]
public class AlertRuleValidationTests
{
    [TestMethod]
    public void ValidRange_ShouldSucceed()
    {
        var rule = new AlertRule(
            1,
            "Temperature",
            10,
            100);

        Assert.IsNotNull(rule);
    }

    [TestMethod]
    public void MinGreaterThanMax_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                100,
                10);
        });
    }
}