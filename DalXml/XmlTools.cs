namespace Dal;

using DO;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

static class XMLTools
{
    const string s_xmlDir = @"..\xml\";
    
    static XMLTools()
    {
        if (!Directory.Exists(s_xmlDir))
            Directory.CreateDirectory(s_xmlDir);
    }

    /// <summary>
    /// Internal helper: ensures an XElement exists, creating it if missing.
    /// </summary>
    private static XElement EnsureElement(XElement root, string name)
    {
        var el = root.Element(name);
        if (el == null)
        {
            el = new XElement(name);
            root.Add(el);
        }
        return el;
    }

    /// <summary>
    /// Converts values to invariant culture strings for consistent serialization.
    /// </summary>
    private static string ToInvariantString(object value) =>
        value switch
        {
            DateTime dt => dt.ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            TimeSpan ts => ts.ToString(),
            IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
            _ => value?.ToString() ?? string.Empty
        };

    #region SaveLoadWithXMLSerializer
    
    /// <summary>
    /// Saves a list of objects to an XML file using XmlSerializer.
    /// </summary>
    public static void SaveListToXMLSerializer<T>(List<T> list, string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            using FileStream file = new(xmlFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
            new XmlSerializer(typeof(List<T>)).Serialize(file, list);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create XML file: {xmlFilePath}, {ex.Message}");
        }
    }
    
    /// <summary>
    /// Loads a list of objects from an XML file using XmlSerializer.
    /// </summary>
    public static List<T> LoadListFromXMLSerializer<T>(string xmlFileName) where T : class
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (!File.Exists(xmlFilePath)) return new();
            using FileStream file = new(xmlFilePath, FileMode.Open);
            XmlSerializer x = new(typeof(List<T>));
            return x.Deserialize(file) as List<T> ?? new();
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to load XML file: {xmlFilePath}, {ex.Message}");
        }
    }
    
    #endregion

    #region SaveLoadWithXElement
    
    /// <summary>
    /// Saves an XElement to an XML file.
    /// </summary>
    public static void SaveListToXMLElement(XElement rootElem, string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            rootElem.Save(xmlFilePath);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to create XML file: {xmlFilePath}, {ex.Message}");
        }
    }
    
    /// <summary>
    /// Loads an XElement from an XML file, creating a default root element if file doesn't exist.
    /// </summary>
    public static XElement LoadListFromXMLElement(string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (File.Exists(xmlFilePath))
                return XElement.Load(xmlFilePath);

            // Create initial root element based on file name
            XElement rootElem =
                xmlFileName.EndsWith("config.xml", StringComparison.OrdinalIgnoreCase)
                || xmlFileName.Equals("data-config.xml", StringComparison.OrdinalIgnoreCase)
                    ? new XElement("Config")
                    : new XElement(Path.GetFileNameWithoutExtension(xmlFileName));

            rootElem.Save(xmlFilePath);
            return rootElem;
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"Failed to load XML file: {xmlFilePath}, {ex.Message}");
        }
    }
    
    #endregion

    #region XmlConfig
    
    /// <summary>
    /// Gets the current integer value from config and increments it for next use.
    /// </summary>
    public static int GetAndIncreaseConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var el = EnsureElement(root, elemName);
        int current = int.TryParse(el.Value, out var v) ? v : 1;
        el.Value = ToInvariantString(current + 1);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
        return current;
    }

    /// <summary>
    /// Gets an integer value from config.
    /// </summary>
    public static int GetConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        int num = root.ToIntNullable(elemName) ?? throw new FormatException($"Cannot convert: {xmlFileName}, {elemName}");
        return num;
    }

    /// <summary>
    /// Sets an integer value in config.
    /// </summary>
    public static void SetConfigIntVal(string xmlFileName, string elemName, int elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = ToInvariantString(elemVal);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a DateTime value from config.
    /// </summary>
    public static DateTime GetConfigDateVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
            throw new FormatException($"Missing config: {xmlFileName}, {elemName}");
        return DateTime.Parse(raw, null, System.Globalization.DateTimeStyles.RoundtripKind);
    }

    /// <summary>
    /// Sets a DateTime value in config.
    /// </summary>
    public static void SetConfigDateVal(string xmlFileName, string elemName, DateTime elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = ToInvariantString(elemVal);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a string value from config.
    /// </summary>
    public static string GetConfigStringVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var val = root.Element(elemName)?.Value;
        if (val is null)
            throw new FormatException($"Missing config: {xmlFileName}, {elemName}");
        return val;
    }

    /// <summary>
    /// Sets a string value in config.
    /// </summary>
    public static void SetConfigStringVal(string xmlFileName, string elemName, string elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal ?? string.Empty;
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a nullable string value from config.
    /// </summary>
    public static string? GetConfigNullableStringVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        return root.Element(elemName)?.Value;
    }

    /// <summary>
    /// Sets a nullable string value in config.
    /// </summary>
    public static void SetConfigNullableStringVal(string xmlFileName, string elemName, string? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal ?? string.Empty;
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a double value from config.
    /// </summary>
    public static double GetConfigDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
            throw new FormatException($"Missing config: {xmlFileName}, {elemName}");
        return double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets a double value in config.
    /// </summary>
    public static void SetConfigDoubleVal(string xmlFileName, string elemName, double elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal.ToString(System.Globalization.CultureInfo.InvariantCulture);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a nullable double value from config.
    /// </summary>
    public static double? GetConfigNullableDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw)) return null;
        return double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets a nullable double value in config.
    /// </summary>
    public static void SetConfigNullableDoubleVal(string xmlFileName, string elemName, double? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    /// <summary>
    /// Gets a TimeSpan value from config.
    /// </summary>
    public static TimeSpan GetConfigTimeSpanVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
            throw new FormatException($"Missing config: {xmlFileName}, {elemName}");
        return TimeSpan.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sets a TimeSpan value in config.
    /// </summary>
    public static void SetConfigTimeSpanVal(string xmlFileName, string elemName, TimeSpan elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal.ToString();
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    
    #endregion

    #region ExtensionFunctions
    
    /// <summary>
    /// Converts an XElement child to a nullable enum.
    /// </summary>
    public static T? ToEnumNullable<T>(this XElement element, string name) where T : struct, Enum =>
        Enum.TryParse<T>((string?)element.Element(name), out var result) ? (T?)result : null;
    
    /// <summary>
    /// Converts an XElement child to a nullable DateTime.
    /// </summary>
    public static DateTime? ToDateTimeNullable(this XElement element, string name) =>
        DateTime.TryParse((string?)element.Element(name), out var result) ? (DateTime?)result : null;
    
    /// <summary>
    /// Converts an XElement child to a nullable double.
    /// </summary>
    public static double? ToDoubleNullable(this XElement element, string name) =>
        double.TryParse((string?)element.Element(name), out var result) ? (double?)result : null;
    
    /// <summary>
    /// Converts an XElement child to a nullable int.
    /// </summary>
    public static int? ToIntNullable(this XElement element, string name) =>
        int.TryParse((string?)element.Element(name), out var result) ? (int?)result : null;
    
    /// <summary>
    /// Converts an XElement child to a nullable TimeSpan.
    /// </summary>
    public static TimeSpan? ToTimeSpanNullable(this XElement element, string name) =>
        TimeSpan.TryParse((string?)element.Element(name), out var result) ? (TimeSpan?)result : null;
    
    #endregion
}