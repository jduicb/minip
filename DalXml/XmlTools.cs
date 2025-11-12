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

    // helper פנימי: יוצר אלמנט אם חסר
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

    // כתיבה אחידה של מספרים/זמנים/תאריכים
    private static string ToInvariantString(object value) =>
        value switch
        {
   DateTime dt => dt.ToString("o", System.Globalization.CultureInfo.InvariantCulture), // round-trip
     TimeSpan ts => ts.ToString(), // כרגיל (ניתן גם "c")
      IFormattable f => f.ToString(null, System.Globalization.CultureInfo.InvariantCulture),
     _ => value?.ToString() ?? string.Empty
        };

    #region SaveLoadWithXMLSerializer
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
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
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
            throw new DalXMLFileLoadCreateException($"fail to load xml file: {xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region SaveLoadWithXElement
    public static void SaveListToXMLElement(XElement rootElem, string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            rootElem.Save(xmlFilePath);
        }
        catch (Exception ex)
        {
            throw new DalXMLFileLoadCreateException($"fail to create xml file: {s_xmlDir + xmlFilePath}, {ex.Message}");
        }
    }
    public static XElement LoadListFromXMLElement(string xmlFileName)
    {
        string xmlFilePath = s_xmlDir + xmlFileName;

        try
        {
            if (File.Exists(xmlFilePath))
         return XElement.Load(xmlFilePath);

            // יצירה ראשונית: לשם קובץ קונפיג נשתמש ב־<Config>, אחרת לפי שם לוגי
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
   throw new DalXMLFileLoadCreateException($"fail to load xml file: {xmlFilePath}, {ex.Message}");
        }
    }
    #endregion

    #region XmlConfig
    public static int GetAndIncreaseConfigIntVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
    var el = EnsureElement(root, elemName);
        int current = int.TryParse(el.Value, out var v) ? v : 1;
        el.Value = ToInvariantString(current + 1);
    XMLTools.SaveListToXMLElement(root, xmlFileName);
   return current;
    }

    public static int GetConfigIntVal(string xmlFileName, string elemName)
    {
 XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
     int num = root.ToIntNullable(elemName) ?? throw new FormatException($"can't convert: {xmlFileName}, {elemName}");
     return num;
    }

    public static void SetConfigIntVal(string xmlFileName, string elemName, int elemVal)
    {
      XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = ToInvariantString(elemVal);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ DateTime ------
    public static DateTime GetConfigDateVal(string xmlFileName, string elemName)
  {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
     throw new FormatException($"missing config: {xmlFileName}, {elemName}");
        return DateTime.Parse(raw, null, System.Globalization.DateTimeStyles.RoundtripKind);
    }

    public static void SetConfigDateVal(string xmlFileName, string elemName, DateTime elemVal)
    {
      XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = ToInvariantString(elemVal);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ String methods ------
    public static string GetConfigStringVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var val = root.Element(elemName)?.Value;
      if (val is null)
     throw new FormatException($"missing config: {xmlFileName}, {elemName}");
        return val;
    }

    public static void SetConfigStringVal(string xmlFileName, string elemName, string elemVal)
    {
  XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal ?? string.Empty;
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ Nullable String methods ------
    public static string? GetConfigNullableStringVal(string xmlFileName, string elemName)
    {
 XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        return root.Element(elemName)?.Value;
  }

    public static void SetConfigNullableStringVal(string xmlFileName, string elemName, string? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal ?? string.Empty;
 XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ Double methods ------
    public static double GetConfigDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
            throw new FormatException($"missing config: {xmlFileName}, {elemName}");
        return double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    public static void SetConfigDoubleVal(string xmlFileName, string elemName, double elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal.ToString(System.Globalization.CultureInfo.InvariantCulture);
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ Nullable Double methods ------
    public static double? GetConfigNullableDoubleVal(string xmlFileName, string elemName)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
     if (string.IsNullOrWhiteSpace(raw)) return null;
return double.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    public static void SetConfigNullableDoubleVal(string xmlFileName, string elemName, double? elemVal)
    {
        XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
    EnsureElement(root, elemName).Value = elemVal?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty;
     XMLTools.SaveListToXMLElement(root, xmlFileName);
    }

    // ------ TimeSpan methods ------
    public static TimeSpan GetConfigTimeSpanVal(string xmlFileName, string elemName)
 {
     XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        var raw = root.Element(elemName)?.Value;
        if (string.IsNullOrWhiteSpace(raw))
        throw new FormatException($"missing config: {xmlFileName}, {elemName}");
        return TimeSpan.Parse(raw, System.Globalization.CultureInfo.InvariantCulture);
    }

    public static void SetConfigTimeSpanVal(string xmlFileName, string elemName, TimeSpan elemVal)
    {
    XElement root = XMLTools.LoadListFromXMLElement(xmlFileName);
        EnsureElement(root, elemName).Value = elemVal.ToString();
        XMLTools.SaveListToXMLElement(root, xmlFileName);
    }
    #endregion


    #region ExtensionFuctions
    public static T? ToEnumNullable<T>(this XElement element, string name) where T : struct, Enum =>
        Enum.TryParse<T>((string?)element.Element(name), out var result) ? (T?)result : null;
    public static DateTime? ToDateTimeNullable(this XElement element, string name) =>
        DateTime.TryParse((string?)element.Element(name), out var result) ? (DateTime?)result : null;
    public static double? ToDoubleNullable(this XElement element, string name) =>
   double.TryParse((string?)element.Element(name), out var result) ? (double?)result : null;
    public static int? ToIntNullable(this XElement element, string name) =>
        int.TryParse((string?)element.Element(name), out var result) ? (int?)result : null;
    public static TimeSpan? ToTimeSpanNullable(this XElement element, string name) =>
        TimeSpan.TryParse((string?)element.Element(name), out var result) ? (TimeSpan?)result : null;
    #endregion

}