namespace Helpers;

/// <summary>
/// Static utility class for geocoding and distance calculations
/// </summary>
static internal class Tools
{
    /// <summary>
    /// Gets coordinates for an address (simplified version - returns mock coordinates).
    /// In production, this would call an external geocoding API.
    /// </summary>
    /// <param name="address">The address to geocode</param>
    /// <returns>Tuple of (Latitude, Longitude)</returns>
    /// <exception cref="BO.BlInvalidAddressException">Thrown when address cannot be geocoded</exception>
    internal static (double Latitude, double Longitude) GetCoordinates(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new BO.BlInvalidAddressException("Address cannot be empty");

        // Simplified implementation - in production, call geocoding API
        // For now, return mock coordinates based on address hash
        var hash = address.GetHashCode();
        var lat = 31.0 + (Math.Abs(hash % 300) / 1000.0); // Israel latitude range: ~29-33
        var lon = 34.0 + (Math.Abs((hash / 300) % 300) / 1000.0); // Israel longitude range: ~34-36

        return (lat, lon);
    }

    /// <summary>
    /// Calculates air distance between two points using Haversine formula.
    /// </summary>
    /// <param name="lat1">Latitude of point 1</param>
    /// <param name="lon1">Longitude of point 1</param>
    /// <param name="lat2">Latitude of point 2</param>
    /// <param name="lon2">Longitude of point 2</param>
    /// <returns>Distance in kilometers</returns>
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
    /// In production, this would call a routing API (Google Maps, etc.).
    /// </summary>
    /// <param name="fromAddress">Starting address</param>
    /// <param name="toAddress">Destination address</param>
    /// <param name="deliveryType">Type of vehicle (affects route calculation)</param>
    /// <returns>Distance in kilometers, or null if calculation failed</returns>
    internal static double? GetDistance(string fromAddress, string toAddress, BO.DeliveryType deliveryType)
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
        catch
        {
            return null; // Return null if geocoding or calculation fails
        }
    }

    /// <summary>
    /// Converts degrees to radians.
    /// </summary>
    private static double ToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }
}
