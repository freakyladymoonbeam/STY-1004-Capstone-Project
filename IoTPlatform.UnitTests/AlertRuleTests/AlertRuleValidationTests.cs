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
        Assert.AreEqual(10.0, rule.MinValue);
        Assert.AreEqual(100.0, rule.MaxValue);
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

    [TestMethod]
    public void MinValueZero_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                0,
                100);
        });
    }

    [TestMethod]
    public void MinValueNegative_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                -10,
                100);
        });
    }

    [TestMethod]
    public void MaxValueZero_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                10,
                0);
        });
    }

    [TestMethod]
    public void MaxValueNegative_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                10,
                -100);
        });
    }

    [TestMethod]
    public void MinEqualsMax_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new AlertRule(
                1,
                "Temperature",
                50,
                50);
        });
    }
}