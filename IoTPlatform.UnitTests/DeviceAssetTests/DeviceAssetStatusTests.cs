using IoTPlatform.Domain.Entities;
using IoTPlatform.Domain.Enums;
using IoTPlatform.Domain.Exceptions;

namespace IoTPlatform.UnitTests.DeviceAssetTests;

[TestClass]
public class DeviceAssetStatusTests
{
    private static DeviceAsset CreateDevice()
    {
        return new DeviceAsset(
            "DEV-12345",
            "Boiler Sensor",
            DateTime.UtcNow);
    }

    [TestMethod]
    public void Registered_To_Active_ShouldSucceed()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);

        Assert.AreEqual(DeviceStatus.Active, device.Status);
    }

    [TestMethod]
    public void Active_To_Maintenance_ShouldSucceed()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Maintenance);

        Assert.AreEqual(DeviceStatus.Maintenance, device.Status);
    }

    [TestMethod]
    public void Active_To_Retired_ShouldSucceed()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Retired);

        Assert.AreEqual(DeviceStatus.Retired, device.Status);
    }

    [TestMethod]
    public void Maintenance_To_Active_ShouldSucceed()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Maintenance);
        device.ChangeStatus(DeviceStatus.Active);

        Assert.AreEqual(DeviceStatus.Active, device.Status);
    }

    [TestMethod]
    public void Maintenance_To_Retired_ShouldSucceed()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Maintenance);
        device.ChangeStatus(DeviceStatus.Retired);

        Assert.AreEqual(DeviceStatus.Retired, device.Status);
    }

    [TestMethod]
    public void Registered_To_Retired_ShouldThrowException()
    {
        var device = CreateDevice();

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(DeviceStatus.Retired);
        });

        Assert.AreEqual(DeviceStatus.Registered, device.Status);
    }

    [TestMethod]
    public void Registered_To_Maintenance_ShouldThrowException()
    {
        var device = CreateDevice();

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(DeviceStatus.Maintenance);
        });

        Assert.AreEqual(DeviceStatus.Registered, device.Status);
    }

    [TestMethod]
    public void Active_To_Registered_ShouldThrowException()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(DeviceStatus.Registered);
        });

        Assert.AreEqual(DeviceStatus.Active, device.Status);
    }

    [TestMethod]
    public void Maintenance_To_Registered_ShouldThrowException()
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Maintenance);

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(DeviceStatus.Registered);
        });

        Assert.AreEqual(DeviceStatus.Maintenance, device.Status);
    }

    [TestMethod]
    [DataRow(DeviceStatus.Registered)]
    [DataRow(DeviceStatus.Active)]
    [DataRow(DeviceStatus.Maintenance)]
    public void Retired_To_AnyOtherStatus_ShouldThrowException(
        DeviceStatus newStatus)
    {
        var device = CreateDevice();

        device.ChangeStatus(DeviceStatus.Active);
        device.ChangeStatus(DeviceStatus.Retired);

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(newStatus);
        });

        Assert.AreEqual(DeviceStatus.Retired, device.Status);
    }

    [TestMethod]
    [DataRow(DeviceStatus.Registered)]
    [DataRow(DeviceStatus.Active)]
    [DataRow(DeviceStatus.Maintenance)]
    [DataRow(DeviceStatus.Retired)]
    public void SameStatusTransition_ShouldThrowException(
        DeviceStatus status)
    {
        var device = CreateDevice();

        if (status != DeviceStatus.Registered)
        {
            device.ChangeStatus(DeviceStatus.Active);
        }

        if (status == DeviceStatus.Maintenance)
        {
            device.ChangeStatus(DeviceStatus.Maintenance);
        }
        else if (status == DeviceStatus.Retired)
        {
            device.ChangeStatus(DeviceStatus.Retired);
        }

        Assert.Throws<DomainException>(() =>
        {
            device.ChangeStatus(status);
        });

        Assert.AreEqual(status, device.Status);
    }
}