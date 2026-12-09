using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.Enums;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.UnitTests.DeviceAssetTests;

[TestClass]
public class DeviceAssetStatusTests
{
    [TestMethod]
    public void Registered_To_Active_ShouldSucceed()
    {
        var device = new DeviceAsset(
            "DEV-12345",
            "Boiler Sensor",
            DateTime.UtcNow);

        device.ChangeStatus(DeviceStatus.Active);

        Assert.AreEqual(
            DeviceStatus.Active,
            device.Status);
    }

    [TestMethod]
    public void Active_To_Registered_ShouldThrowException()
    {
        var device = new DeviceAsset(
            "DEV-12345",
            "Boiler Sensor",
            DateTime.UtcNow);

        device.ChangeStatus(DeviceStatus.Active);

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(DeviceStatus.Registered);
        });
    }
}