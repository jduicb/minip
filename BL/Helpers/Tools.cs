using System.Net.Http;
using System.Text.Json;
using System.Xml.Linq;
using System.Collections.Concurrent;
using System.Globalization;
using System.Diagnostics;
using System.Linq;

namespace Helpers;

/// <summary>
/// Static utility class for geocoding and distance calculations.
/// Provides simplified implementations - in production would use external APIs.
/// </summary>
static internal class Tools
{
    // LocationIQ API key provided by the user
    private const string API_KEY = "pk.e6c8eee693d8875f3e6bd7e8aa05b6ce";

    private static readonly HttpClient s_client = new()
    {
        DefaultRequestHeaders =
        {
            { "User-Agent", "MiniProject_Student_App" }
        }
    };

    // Cache by normalized address string
    private static readonly ConcurrentDictionary<string, (double, double)>
        s_coordCache = new();

    // Cache by normalized from-to-type key
    private static readonly ConcurrentDictionary<string, double?>
        s_distanceCache = new();

    /// <summary>
    /// Returns a string with all public properties and their values of the given object.
    /// Example: "ClassName { Prop1 = val1, Prop2 = val2 }".
    /// </summary>
    /// <typeparam name="T">Type of the object.</typeparam>
    /// <param name="obj">Object to stringify.</param>
    /// <returns>
    /// The formatted property string.
    /// </returns>
    internal static string ToStringProperty<T>(this T obj) where T : class
    {
        if (obj is null) return "<null>";

        var type = obj.GetType();
        var props = type.GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
        var parts = props.Select(p =>
        {
            object? val;
            try { val = p.GetValue(obj); }
            catch { val = "<unavailable>"; }
            return $"{p.Name} = {val}";
        });
        return $"{type.Name} {{ {string.Join(", ", parts)} }}";
    }

    /// <summary>
    /// Asynchronously gets coordinates for an address using LocationIQ.
    /// Caches results in-memory to avoid repeated network calls.
    /// </summary>
    /// <param name="address">Address value.</param>
    /// <returns>
    /// The latitude and longitude.
    /// </returns>
    /// <exception cref="BO.BlInvalidAddressException">
    /// Thrown when input is invalid.
    /// </exception>
    internal static async System.Threading.Tasks.Task<(double Latitude, double Longitude)> GetCoordinatesAsync(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new BO.BlInvalidAddressException("Address cannot be empty");

        var key = address.Trim().ToLowerInvariant();
        if (s_coordCache.TryGetValue(key, out var cached))
            return cached;

        try
        {
            // Restrict search to Israel and escape address
            var encoded = Uri.EscapeDataString(address);
            var url = $"https://us1.locationiq.com/v1/search.php?key={API_KEY}&q={encoded}&format=json&limit=1&accept-language=he&countrycodes=il";
            using var res = await s_client.GetAsync(url).ConfigureAwait(false);
            if (!res.IsSuccessStatusCode)
                throw new BO.BlInvalidAddressException($"Geocoding failed: {res.StatusCode}");

            var content = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
            {
                var first = root[0];
                var latStr = first.GetProperty("lat").GetString();
                var lonStr = first.GetProperty("lon").GetString();
                if (!string.IsNullOrWhiteSpace(latStr) && !string.IsNullOrWhiteSpace(lonStr)
                    && double.TryParse(latStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
                    && double.TryParse(lonStr, NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
                {
                    var tuple = (lat, lon);
                    s_coordCache[key] = tuple;
                    return tuple;
                }
            }

            throw new BO.BlInvalidAddressException("Address could not be geocoded");
        }
        catch (BO.BlInvalidAddressException)
        {
            throw;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Geocoding error for '{address}': {ex.GetType().Name} - {ex.Message}");
            throw new BO.BlInvalidAddressException("Geocoding error");
        }
    }

    /// <summary>
    /// Synchronously gets coordinates from cache only. Does NOT perform network calls.
    /// Throws BlInvalidAddressException when address is not cached.
    /// </summary>
    internal static (double Latitude, double Longitude) GetCoordinatesSync(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new BO.BlInvalidAddressException("Address cannot be empty");

        var key = address.Trim().ToLowerInvariant();
        if (s_coordCache.TryGetValue(key, out var cached))
            return cached;

        throw new BO.BlInvalidAddressException("Address must be geocoded first. Use GetCoordinatesAsync to populate cache.");
    }

    /// <summary>
    /// Asynchronously gets routing distance (in kilometers) between two addresses using LocationIQ Directions API.
    /// Uses cached coordinates and cached route results when available.
    /// Returns null when routing cannot be determined.
    /// </summary>
    /// <param name="fromAddress">From address.</param>
    /// <param name="toAddress">To address.</param>
    /// <param name="deliveryType">Delivery type.</param>
    /// <returns>
    /// The distance in kilometers, or null when unavailable.
    /// </returns>
    internal static async System.Threading.Tasks.Task<double?> GetDistanceAsync(string? fromAddress, string? toAddress, BO.DeliveryType deliveryType)
    {
        if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
            return null;

        var fromKey = fromAddress.Trim().ToLowerInvariant();
        var toKey = toAddress.Trim().ToLowerInvariant();
        var cacheKey = $"{fromKey}||{toKey}||{deliveryType}";
        if (s_distanceCache.TryGetValue(cacheKey, out var cached))
            return cached;

        try
        {
            var (lat1, lon1) = await GetCoordinatesAsync(fromAddress).ConfigureAwait(false);
            var (lat2, lon2) = await GetCoordinatesAsync(toAddress).ConfigureAwait(false);

            var profile = deliveryType switch
            {
                BO.DeliveryType.Foot => "walking",
                BO.DeliveryType.Bicycle => "cycling",
                _ => "driving"
            };

            var lon1s = lon1.ToString(CultureInfo.InvariantCulture);
            var lat1s = lat1.ToString(CultureInfo.InvariantCulture);
            var lon2s = lon2.ToString(CultureInfo.InvariantCulture);
            var lat2s = lat2.ToString(CultureInfo.InvariantCulture);

            var url = $"https://us1.locationiq.com/v1/directions/{profile}/{lon1s},{lat1s};{lon2s},{lat2s}?key={API_KEY}&overview=false";
            using var res = await s_client.GetAsync(url).ConfigureAwait(false);
            if (!res.IsSuccessStatusCode)
            {
                Debug.WriteLine($"Routing API returned {res.StatusCode} for {fromAddress} -> {toAddress}");
                s_distanceCache[cacheKey] = null;
                return null;
            }

            var content = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            if (root.TryGetProperty("routes", out var routes) && routes.ValueKind == JsonValueKind.Array && routes.GetArrayLength() > 0)
            {
                var first = routes[0];
                if (first.TryGetProperty("distance", out var distEl) && distEl.TryGetDouble(out var distMeters))
                {
                    var km = distMeters / 1000.0;
                    s_distanceCache[cacheKey] = km;
                    return km;
                }
            }

            s_distanceCache[cacheKey] = null;
            return null;
        }
        catch (BO.BlInvalidAddressException ex)
        {
            // Do not throw here - simulator should survive invalid addresses
            Debug.WriteLine($"Invalid address for distance: {ex.Message}");
            s_distanceCache[cacheKey] = null;
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Distance calculation failed: From='{fromAddress}', To='{toAddress}', DeliveryType={deliveryType}, Error={ex.GetType().Name}: {ex.Message}");
            s_distanceCache[cacheKey] = null;
            return null;
        }
    }

    /// <summary>
    /// Converts degrees to radians.
    /// </summary>
    /// <param name="degrees">Angle in degrees.</param>
    /// <returns>
    /// Angle in radians.
    /// </returns>
    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }

    /// <summary>
    /// Synchronous wrapper for legacy code that expects a blocking call.
    /// Only returns cached results - does NOT perform network calls.
    /// Returns null coordinates (0,0) if address is not in cache.
    /// For actual geocoding, use GetCoordinatesAsync.
    /// </summary>
    /// <param name="address">Address value.</param>
    /// <returns>
    /// The latitude and longitude.
    /// </returns>
    internal static (double Latitude, double Longitude) GetCoordinates(string? address)
    {
        // Return default coordinates when address is empty or not provided
        if (string.IsNullOrWhiteSpace(address))
            return (0, 0);

        var key = address.Trim().ToLowerInvariant();
        if (s_coordCache.TryGetValue(key, out var cached))
            return cached;

        // Return default coordinates when not cached - caller should use async version
        Debug.WriteLine($"⚠️ GetCoordinates: Address '{address}' not in cache. Use GetCoordinatesAsync for network calls.");
        return (0, 0);
    }

    /// <summary>
    /// Re-add Haversine air distance implementation for synchronous callers.
    /// </summary>
    /// <param name="lat1">Start latitude.</param>
    /// <param name="lon1">Start longitude.</param>
    /// <param name="lat2">End latitude.</param>
    /// <param name="lon2">End longitude.</param>
    /// <returns>
    /// The distance in kilometers.
    /// </returns>
    internal static double GetAirDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371; // Earth's radius in km

        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }

    /// <summary>
    /// Synchronous wrapper for legacy callers for distance calculation.
    /// Only returns cached results - does NOT perform network calls.
    /// Returns null if distance is not in cache.
    /// For actual routing, use GetDistanceAsync.
    /// </summary>
    /// <param name="fromAddress">From address.</param>
    /// <param name="toAddress">To address.</param>
    /// <param name="deliveryType">Delivery type.</param>
    /// <returns>
    /// The cached distance in kilometers, or null when unavailable.
    /// </returns>
    internal static double? GetDistance(string? fromAddress, string? toAddress, BO.DeliveryType deliveryType)
    {
        if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
            return null;

        var fromKey = fromAddress.Trim().ToLowerInvariant();
        var toKey = toAddress.Trim().ToLowerInvariant();
        var cacheKey = $"{fromKey}||{toKey}||{deliveryType}";

        if (s_distanceCache.TryGetValue(cacheKey, out var cached))
            return cached;

        // Return null when not cached - caller should use async version for network calls
        Debug.WriteLine($"⚠️ GetDistance: Route '{fromAddress}' -> '{toAddress}' not in cache. Use GetDistanceAsync for network calls.");
        return null;
    }
}
