namespace Helpers;

/// <summary>
/// Static utility class for geocoding and distance calculations.
/// Provides simplified implementations - in production would use external APIs.
/// </summary>
static internal class Tools
{
    /// <summary>
    /// Returns a string with all public properties and their values of the given object.
    /// Example: "ClassName { Prop1 = val1, Prop2 = val2 }".
    /// </summary>
    /// <typeparam name="T">Type of the object</typeparam>
    /// <param name="obj">Object to stringify</param>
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
    /// Gets coordinates for an address (simplified version - returns mock coordinates).
    /// In production, this would call an external geocoding API like Google Maps or Nominatim.
    /// </summary>
    /// <param name="address">The address to geocode</param>
    /// <returns>Tuple of (Latitude, Longitude) in decimal degrees</returns>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address cannot be geocoded</exception>
    /// <remarks>
    /// Current implementation generates deterministic mock coordinates based on stable address hash.
    /// Coordinates are within Israel's approximate bounding box (lat: 29-33, lon: 34-36).
    /// Replace with actual API call in production:
    /// - Google Maps Geocoding API
    /// - OpenStreetMap Nominatim
    /// - Azure Maps
    /// </remarks>
    internal static (double Latitude, double Longitude) GetCoordinates(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new BO.BlInvalidAddressException("Address cannot be empty");

        // ✅ FIX: Use stable, deterministic hash instead of GetHashCode()
        // GetHashCode() returns different values across runs/platforms
        var stableHash = GetStableHashCode(address);
        var lat = 31.0 + (Math.Abs(stableHash % 300) / 1000.0); // Israel latitude range: ~29-33
        var lon = 34.0 + (Math.Abs((stableHash / 300) % 300) / 1000.0); // Israel longitude range: ~34-36

        return (lat, lon);
    }

    /// <summary>
    /// Calculates a stable, deterministic hash code for a string.
    /// Unlike string.GetHashCode(), this returns the same value across different runs and platforms.
    /// </summary>
    /// <param name="str">String to hash</param>
    /// <returns>Stable 32-bit hash code</returns>
    private static int GetStableHashCode(string str)
    {
        unchecked
        {
            int hash1 = 5381;
            int hash2 = hash1;

            for (int i = 0; i < str.Length; i += 2)
            {
                hash1 = ((hash1 << 5) + hash1) ^ str[i];
                if (i + 1 < str.Length)
                    hash2 = ((hash2 << 5) + hash2) ^ str[i + 1];
            }

            return hash1 + (hash2 * 1566083941);
        }
    }

    /// <summary>
    /// Calculates air distance between two points using Haversine formula.
    /// </summary>
    /// <param name="lat1">Latitude of point 1 in decimal degrees</param>
    /// <param name="lon1">Longitude of point 1 in decimal degrees</param>
    /// <param name="lat2">Latitude of point 2 in decimal degrees</param>
    /// <param name="lon2">Longitude of point 2 in decimal degrees</param>
    /// <returns>Distance in kilometers (great-circle distance)</returns>
    /// <remarks>
    /// Uses the Haversine formula to calculate the shortest distance between two points on a sphere.
    /// Assumes Earth radius of 6,371 km (mean radius).
    /// Formula: a = sin²(Δφ/2) + cos φ1 ⋅ cos φ2 ⋅ sin²(Δλ/2)
    ///          c = 2 ⋅ atan2(√a, √(1−a))
    ///          d = R ⋅ c
    /// where φ is latitude, λ is longitude, R is earth's radius
    /// </remarks>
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
    /// Gets actual driving/walking distance between two addresses.
    /// In production, this would call a routing API (Google Maps, OSRM, etc.).
    /// </summary>
    /// <param name="fromAddress">Starting address</param>
    /// <param name="toAddress">Destination address</param>
    /// <param name="deliveryType">Type of vehicle (affects route calculation)</param>
    /// <returns>Distance in kilometers, or null if calculation failed</returns>
    /// <remarks>
    /// Current implementation applies vehicle-type multipliers to air distance:
    /// - Car: 1.3x (uses highways, may have longer but faster routes)
    /// - Motorcycle: 1.25x (can navigate traffic easier)
    /// - Bicycle: 1.4x (avoids highways, uses bike paths)
    /// - Foot: 1.5x (uses shortest walking paths)
    /// 
    /// In production, replace with actual routing API:
    /// - Google Maps Directions API
    /// - OSRM (Open Source Routing Machine)
    /// - Azure Maps Route API
    /// - GraphHopper
    /// </remarks>
    internal static double? GetDistance(string? fromAddress, string? toAddress, BO.DeliveryType deliveryType)
    {
        try
        {
            // Get coordinates for both addresses
            var (lat1, lon1) = GetCoordinates(fromAddress);
            var (lat2, lon2) = GetCoordinates(toAddress);

            // Calculate air distance
            var airDistance = GetAirDistance(lat1, lon1, lat2, lon2);

            // Apply a multiplier based on delivery type (simulating actual roads)
            // In production, this would be replaced by actual routing API
            var multiplier = deliveryType switch
            {
                BO.DeliveryType.Car => 1.3,      // Cars use highways
                BO.DeliveryType.Motorcycle => 1.25, // Motorcycles can navigate easier
                BO.DeliveryType.Bicycle => 1.4,  // Bicycles avoid highways
                BO.DeliveryType.Foot => 1.5,     // Walking takes shortest paths
                _ => 1.3
            };

            return airDistance * multiplier;
        }
        catch (Exception ex)
        {
            // ✅ FIX: Log the error with context instead of silently returning null
            System.Diagnostics.Debug.WriteLine(
                $"⚠️ Distance calculation failed: From='{fromAddress}', To='{toAddress}', " +
                $"DeliveryType={deliveryType}, Error={ex.GetType().Name}: {ex.Message}");
            
            // In production, use proper logging framework:
            // _logger.LogWarning(ex, "Distance calculation failed for {From} -> {To}", fromAddress, toAddress);
            
            return null; // Return null if geocoding or calculation fails
        }
    }

    /// <summary>
    /// Converts degrees to radians.
    /// </summary>
    /// <param name="degrees">Angle in degrees</param>
    /// <returns>Angle in radians</returns>
    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
