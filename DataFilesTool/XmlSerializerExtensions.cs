using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using System.Xml;
using System.IO;
using System.IO.Compression;

namespace emulatorLauncher
{
    static class XmlSerializerExtensions
    {
        public static T FromXmlString<T>(this string xml) where T : class
        {
            if (string.IsNullOrEmpty(xml))
                return default(T);

            XmlSerializer serializer = new XmlSerializer(typeof(T));

            using (StringReader sr = new StringReader(xml))
                return serializer.Deserialize(sr) as T;
        }

        public static T FromXml<T>(this string xmlPathName) where T : class
        {
            if (string.IsNullOrEmpty(xmlPathName))
                return default(T);

            XmlSerializer serializer = new XmlSerializer(typeof(T));

            if (Path.GetExtension(xmlPathName) == ".gz")
            {
                using (FileStream sr = new FileStream(xmlPathName, FileMode.Open, FileAccess.Read))
                using (GZipStream decompressionStream = new GZipStream(sr, CompressionMode.Decompress))
                    return serializer.Deserialize(decompressionStream) as T;
            }
            else
            {
                using (FileStream sr = new FileStream(xmlPathName, FileMode.Open, FileAccess.Read))
                    return serializer.Deserialize(sr) as T;
            }
        }

        public static string ToXml<T>(this T obj, bool omitXmlDeclaration = false)
        {
            return obj.ToXml(new XmlWriterSettings
            {
                Encoding = new UTF8Encoding(false),
                Indent = true,
                OmitXmlDeclaration = omitXmlDeclaration
            });
        }

        public static string ToXml<T>(this T obj, XmlWriterSettings xmlWriterSettings)
        {
            if (Equals(obj, default(T)))
                return String.Empty;

            using (var memoryStream = new MemoryStream())
            {
                var xmlSerializer = new XmlSerializer(obj.GetType());

                var xmlnsEmpty = new XmlSerializerNamespaces();
                xmlnsEmpty.Add(String.Empty, String.Empty);

                using (var xmlTextWriter = XmlWriter.Create(memoryStream, xmlWriterSettings))
                {
                    xmlSerializer.Serialize(xmlTextWriter, obj, xmlnsEmpty);
                    memoryStream.Seek(0, SeekOrigin.Begin); //Rewind the Stream.
                }

                var xml = xmlWriterSettings.Encoding.GetString(memoryStream.ToArray());
                return xml;
            }
        }
    }
}
