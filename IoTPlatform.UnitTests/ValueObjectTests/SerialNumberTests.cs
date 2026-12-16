using IoTPlatform.Domain.ValueObjects;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.UnitTests.ValueObjectTests;

[TestClass]
public class SerialNumberTests
{
    [TestMethod]
    public void ValidSerialNumber_ShouldSucceed()
    {
        var serialNumber = new SerialNumber("DEV-12345");

        Assert.AreEqual("DEV-12345", serialNumber.Value);
    }

    [TestMethod]
    public void InvalidSerialNumber_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new SerialNumber("INVALID");
        });
    }

    [TestMethod]
    public void MissingPrefix_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new SerialNumber("12345");
        });
    }

    [TestMethod]
    public void IncorrectDigitCount_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new SerialNumber("DEV-1234");
        });
    }

    [TestMethod]
    public void EmptySerialNumber_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new SerialNumber("");
        });
    }

    [TestMethod]
    public void SameValue_ShouldBeEqual()
    {
        var first = new SerialNumber("DEV-12345");
        var second = new SerialNumber("DEV-12345");

        Assert.AreEqual(first, second);
    }

    [TestMethod]
    public void DifferentValues_ShouldNotBeEqual()
    {
        var first = new SerialNumber("DEV-12345");
        var second = new SerialNumber("DEV-54321");

        Assert.AreNotEqual(first, second);
    }

    [TestMethod]
    public void ToString_ShouldReturnSerialNumber()
    {
        var serialNumber = new SerialNumber("DEV-12345");

        Assert.AreEqual("DEV-12345", serialNumber.ToString());
    }
}