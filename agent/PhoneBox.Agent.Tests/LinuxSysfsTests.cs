using PhoneBox.Agent;
using Xunit;

namespace PhoneBox.Agent.Tests;

public sealed class LinuxSysfsTests
{
    [Fact]
    public void ParsesBatteryAndSkipsDeviceScope()
    {
        using var fs = new FakeSysfs();
        var ignored = fs.Dir("power/BAT0");
        fs.Write(ignored, "type", "Battery"); fs.Write(ignored, "scope", "Device"); fs.Write(ignored, "capacity", "99");
        var bat = fs.Dir("power/BAT1");
        fs.Write(bat, "type", "Battery"); fs.Write(bat, "capacity", "50"); fs.Write(bat, "status", "Discharging");
        fs.Write(bat, "energy_now", "20000000"); fs.Write(bat, "energy_full", "40000000"); fs.Write(bat, "energy_full_design", "50000000"); fs.Write(bat, "power_now", "10000000");
        var result = UnixSystem.Battery(fs.PathOf("power"));
        Assert.NotNull(result);
        Assert.Equal(50, result.Capacity); Assert.Equal("Discharging", result.Status);
        Assert.Equal(10, result.PowerW); Assert.Equal(20, result.EnergyNowWh); Assert.Equal(.8, result.Health); Assert.Equal(2, result.RemainingHours);
    }

    [Fact]
    public void ParsesFansIncludingStoppedFan()
    {
        using var fs = new FakeSysfs();
        var hw = fs.Dir("hwmon/hwmon0");
        fs.Write(hw, "name", "dell_smm"); fs.Write(hw, "fan1_input", "0"); fs.Write(hw, "fan1_label", "CPU Fan"); fs.Write(hw, "fan2_input", "1200");
        var fans = UnixSystem.Fans(fs.PathOf("hwmon"));
        Assert.Equal(2, fans.Count); Assert.Equal("dell_smm · CPU Fan", fans[0].Name); Assert.Equal(0, fans[0].Rpm); Assert.Equal(1200, fans[1].Rpm);
    }

    private sealed class FakeSysfs : IDisposable
    {
        private readonly string _root = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        public string PathOf(string path) => System.IO.Path.Combine(_root, path);
        public string Dir(string path) { var d = PathOf(path); Directory.CreateDirectory(d); return d; }
        public void Write(string dir, string name, string value) => File.WriteAllText(System.IO.Path.Combine(dir, name), value);
        public void Dispose() => Directory.Delete(_root, true);
    }
}
