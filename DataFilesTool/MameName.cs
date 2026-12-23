using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using emulatorLauncher;
using System.Xml.Serialization;
using System.ComponentModel;

namespace DataFilesTool
{
    [XmlType("rom")]
    [XmlRoot("rom")]
    public class MameName
    {
        public MameName()
        {
            Cores = new List<MameNameCore>();
        }
        
        [XmlAttribute("id")]
        public string RomName { get; set; }

        [XmlAttribute("vert")]
        [DefaultValue(false)]
        public bool Vertical { get; set; }

        [XmlAttribute("gun")]
        [DefaultValue(false)]
        public bool Lightgun { get; set; }

        [XmlAttribute("wheel")]
        [DefaultValue(false)]
        public bool Wheel { get; set; }

        [DefaultValue(null)]
        [XmlAttribute("name")]
        public string DisplayName { get; set; }

        [XmlElement("core")]
        public List<MameNameCore> Cores { get; set; }

        [XmlAttribute("bios")]
        [DefaultValue(false)]
        public bool Bios { get; set; }

        [XmlAttribute("device")]
        [DefaultValue(false)]
        public bool Device { get; set; }

        [DefaultValue(null)]
        [XmlAttribute("cloneof")]
        public string CloneOf { get; set; }

        [XmlIgnore]
        public int CloneOfPriority { get; set; } = int.MaxValue;

        public override string ToString()
        {
            return DisplayName;
        }

        public string ToXml()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<game");

            if (Vertical)
                sb.Append(" vert=\"true\"");

            if (Lightgun)
                sb.Append(" gun=\"true\"");

            sb.AppendLine(">");
            sb.AppendLine("  <mamename>"+RomName+"</mamename>");
            sb.AppendLine("  <realname>"+DisplayName+"</realname>");
            sb.AppendLine("</game>");

            return sb.ToString();

        }
    }

    public class MameNameCore
    {
        public override string ToString()
        {
            return id;
        }

        public int GetSortOrder()
        {
            switch (driverStatus)
            {
                case "good":
                    return 0;
                case "imperfect":
                    return 1;
                case "preliminary":
                    return 2;
                case "protection":
                    return 3;
            }

            return 4;
        }


        [XmlAttribute("id")]
        public string id { get; set; }

        [XmlAttribute("q")]
        [DefaultValue("good")]
        public string driverStatus { get; set; }

        [XmlAttribute("crc")]
        [DefaultValue("")]
        public string crc
        {
            get
            {
                if (_roms != null)
                    return string.Join(",", _roms.Where(v => v.crc != null).Select(v => v.crc).OrderBy(v => v).ToArray());

                return null;
            }
            set
            {
            }
        }

        private List<rom> _roms;

        [XmlIgnore]
        public List<rom> roms
        {
            get
            {
                return _roms ?? new List<rom>();
            }
            set
            {
                _roms = value.ToList();
            }
        }
    }

    [XmlType("games")]
    [XmlRoot("games")]
    public class MameNames
    {
        [XmlElement("game")]
        public List<MameName> Games { get; set; }
    }
}
