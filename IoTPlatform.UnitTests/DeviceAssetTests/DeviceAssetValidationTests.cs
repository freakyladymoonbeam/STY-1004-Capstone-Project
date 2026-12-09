using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.UnitTests.DeviceAssetTests;

[TestClass]
public class DeviceAssetValidationTests
{
    [TestMethod]
    public void Constructor_WithValidSerialNumber_ShouldSucceed()
    {
        var device = new DeviceAsset(
            "DEV-12345",
            "Boiler Sensor",
            DateTime.UtcNow);

        Assert.IsNotNull(device);
    }

    [TestMethod]
    public void Constructor_WithInvalidSerialNumber_ShouldThrowException()
    {
        Assert.Throws<DomainException>(() =>
        {
            new DeviceAsset(
                "INVALID",
                "Boiler Sensor",
                DateTime.UtcNow);
        });
    }
}