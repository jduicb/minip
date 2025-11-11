// File: XmlTools.cs
// Project: DalXml
// Description: Utility class for loading, saving, and handling configuration XML files.

using System;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Dal
{
    internal static class XMLTools
    {
        // ------------------------------------------------------------
        // Basic: Load/Save XElement
        // ------------------------------------------------------------

        /// <summary>
        /// Loads an XML file into an XElement.
        /// Creates a new file with an empty root element if the file does not exist.
        /// </summary>
        public static XElement LoadListFromXMLElement(string xmlFileName)
        {
            if (string.IsNullOrWhiteSpace(xmlFileName))
                throw new ArgumentException("XML file name must not be empty.", nameof(xmlFileName));

            if (!File.Exists(xmlFileName))
            {
                string rootName = xmlFileName.Contains("config", StringComparison.OrdinalIgnoreCase)
                                  ? "Config"
                                  : "Root";
                var root = new XElement(rootName);
                SaveListToXMLElement(root, xmlFileName);
                return root;
            }

            using var fs = File.Open(xmlFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            return XElement.Load(fs);
        }

        /// <summary>
        /// Saves a given XElement to a file (overwrites).
        /// </summary>
        public static void SaveListToXMLElement(XElement rootElem, string xmlFileName)
        {
            if (rootElem is null)
                throw new ArgumentNullException(nameof(rootElem));

            if (string.IsNullOrWhiteSpace(xmlFileName))
                throw new ArgumentException("XML file name must not be empty.", nameof(xmlFileName));

            using var fs = File.Open(xmlFileName, FileMode.Create, FileAccess.Write, FileShare.None);
            rootElem.Save(fs);
        }

        // ------------------------------------------------------------
        // XmlConfig: Helper methods for configuration XML files
        // ------------------------------------------------------------

        #region XmlConfig - int

        public static int GetConfigIntVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            if (!int.TryParse(el.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                throw new FormatException($"invalid int at: {file}/{key}");
            return v;
        }

        public static void SetConfigIntVal(string file, string key, int value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value.ToString(CultureInfo.InvariantCulture);
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        /// <summary>
        /// Reads the current integer value, increments it by 1, writes it back, and returns the original value.
        /// </summary>
        public static int GetAndIncreaseConfigIntVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            if (!int.TryParse(el.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v))
                throw new FormatException($"invalid int at: {file}/{key}");
            el.Value = (v + 1).ToString(CultureInfo.InvariantCulture);
            SaveListToXMLElement(root, file);
            return v;
        }

        #endregion

        // ------------------------------------------------------------
        // XmlSerializer helpers for List<T>
        // ------------------------------------------------------------

        /// <summary>
        /// Loads a list of objects from an XML file using XmlSerializer.
        /// If the file does not exist or is empty, returns an empty list.
        /// An optional rootName can be supplied to override the default ArrayOf* root element.
        /// </summary>
        public static List<T> LoadListFromXMLSerializer<T>(string xmlFileName, string? rootName = null)
        {
            if (string.IsNullOrWhiteSpace(xmlFileName))
                throw new ArgumentException("XML file name must not be empty.", nameof(xmlFileName));

            // Build serializer with or without custom root name
            XmlSerializer serializer = rootName is null
                ? new XmlSerializer(typeof(List<T>))
                : new XmlSerializer(typeof(List<T>), new XmlRootAttribute(rootName));

            if (!File.Exists(xmlFileName))
                return new List<T>();

            // If file exists but is empty, return empty list
            var fileInfo = new FileInfo(xmlFileName);
            if (fileInfo.Length == 0)
                return new List<T>();

            using var fs = File.Open(xmlFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                return serializer.Deserialize(fs) as List<T> ?? new List<T>();
            }
            catch
            {
                // If deserialization fails, return empty list rather than throwing
                return new List<T>();
            }
        }

        /// <summary>
        /// Saves a list of objects to an XML file using XmlSerializer.
        /// This method overwrites the file content. An optional rootName can be supplied to override the default ArrayOf* root element.
        /// </summary>
        public static void SaveListToXMLSerializer<T>(List<T> list, string xmlFileName, string? rootName = null)
        {
            if (list is null)
                throw new ArgumentNullException(nameof(list));
            if (string.IsNullOrWhiteSpace(xmlFileName))
                throw new ArgumentException("XML file name must not be empty.", nameof(xmlFileName));

            XmlSerializer serializer = rootName is null
                ? new XmlSerializer(typeof(List<T>))
                : new XmlSerializer(typeof(List<T>), new XmlRootAttribute(rootName));

            using var fs = File.Open(xmlFileName, FileMode.Create, FileAccess.Write, FileShare.None);
            serializer.Serialize(fs, list);
        }

        #region XmlConfig - DateTime

        public static DateTime GetConfigDateVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            if (DateTime.TryParse(el.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var iso))
                return iso;
            if (!DateTime.TryParse(el.Value, out var dt))
                throw new FormatException($"invalid DateTime at: {file}/{key}");
            return dt;
        }

        public static void SetConfigDateVal(string file, string key, DateTime value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value.ToString("o", CultureInfo.InvariantCulture);
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        #endregion

        #region XmlConfig - string (+ nullable)

        public static string GetConfigStringVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            return el.Value ?? string.Empty;
        }

        public static void SetConfigStringVal(string file, string key, string value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value ?? string.Empty;
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        public static string? GetConfigNullableStringVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var s = el?.Value?.Trim();
            return string.IsNullOrEmpty(s) ? null : s;
        }

        public static void SetConfigNullableStringVal(string file, string key, string? value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value ?? string.Empty;
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        #endregion

        #region XmlConfig - double (+ nullable)

        public static double GetConfigDoubleVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            if (!double.TryParse(el.Value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var v))
                throw new FormatException($"invalid double at: {file}/{key}");
            return v;
        }

        public static void SetConfigDoubleVal(string file, string key, double value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value.ToString(CultureInfo.InvariantCulture);
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        public static double? GetConfigNullableDoubleVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var s = el?.Value?.Trim();
            if (string.IsNullOrEmpty(s)) return null;
            if (!double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out var v))
                throw new FormatException($"invalid double at: {file}/{key}");
            return v;
        }

        public static void SetConfigNullableDoubleVal(string file, string key, double? value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        #endregion

        #region XmlConfig - TimeSpan

        public static TimeSpan GetConfigTimeSpanVal(string file, string key)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key) ?? throw new FormatException($"missing element: {file}/{key}");
            if (TimeSpan.TryParseExact(el.Value, "c", CultureInfo.InvariantCulture, out var ts))
                return ts;
            if (!TimeSpan.TryParse(el.Value, out var ts2))
                throw new FormatException($"invalid TimeSpan at: {file}/{key}");
            return ts2;
        }

        public static void SetConfigTimeSpanVal(string file, string key, TimeSpan value)
        {
            var root = LoadListFromXMLElement(file);
            var el = root.Element(key);
            var text = value.ToString("c", CultureInfo.InvariantCulture);
            if (el is null) root.Add(new XElement(key, text));
            else el.Value = text;
            SaveListToXMLElement(root, file);
        }

        #endregion
    }
}
