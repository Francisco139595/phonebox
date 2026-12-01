using System.Text.Json;

namespace PhoneBox.Agent;

/// <summary>Refreshes the weather location from the computer's public IP when enabled in Settings.</summary>
public sealed class WeatherLocationMonitor(ConfigStore config, ILogger<WeatherLocationMonitor> log) : BackgroundService
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        // checks every minute so switching the option on takes effect at once; looks the IP up at most every 3 hours
        var last = DateTime.MinValue;
        while (!ct.IsCancellationRequested)
        {
            if (!config.Get().Weather.AutoLocate) last = DateTime.MinValue;
            else if (DateTime.UtcNow - last >= TimeSpan.FromHours(3))
            {
                last = DateTime.UtcNow;
                try
                {
                    var loc = await Locate(ct);
                    var current = config.Get();
                    if (current.Weather.AutoLocate && !string.Equals(current.Weather.City, loc.City, StringComparison.OrdinalIgnoreCase))
                    {
                        var copy = JsonSerializer.Deserialize<AgentConfig>(JsonSerializer.Serialize(current, ConfigStore.WriteOpts), ConfigStore.ReadOpts)!;
                        copy.Weather.City = loc.City;
                        copy.Weather.Lat = loc.Lat;
                        copy.Weather.Lon = loc.Lon;
                        config.Save(JsonSerializer.Serialize(copy, ConfigStore.WriteOpts));
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
                catch (Exception ex) { log.LogDebug("weather location: {Msg}", ex.Message); }
            }
            await Task.Delay(TimeSpan.FromMinutes(1), ct);
        }
    }

    internal async Task<(string City, double Lat, double Lon)> Locate(CancellationToken ct)
    {
        try
        {
            using var doc = JsonDocument.Parse(await _http.GetStringAsync("https://ipapi.co/json/", ct));
            var r = doc.RootElement;
            return (r.GetProperty("city").GetString()!, r.GetProperty("latitude").GetDouble(), r.GetProperty("longitude").GetDouble());
        }
        catch
        {
            using var doc = JsonDocument.Parse(await _http.GetStringAsync("https://ipwho.is/", ct));
            var r = doc.RootElement;
            if (r.TryGetProperty("success", out var ok) && !ok.GetBoolean()) throw new InvalidOperationException("IP location failed");
            return (r.GetProperty("city").GetString()!, r.GetProperty("latitude").GetDouble(), r.GetProperty("longitude").GetDouble());
        }
    }
}
