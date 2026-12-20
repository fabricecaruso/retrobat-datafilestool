using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace DataFilesTool
{
    public class mame
    {
        [XmlAttribute]
        public string build { get; set; }

        [XmlElement("machine")]
        public List<machine> machines { get; set; }

        [XmlElement("game")]
        public List<machine> games { get; set; }
    }
    
    public class machine
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string isbios { get; set; }

        [XmlAttribute]
        public string isdevice { get; set; }

        [XmlAttribute]
        public string ismechanical { get; set; }

        [XmlAttribute]
        public string runnable { get; set; }

        [XmlAttribute]
        public string cloneof { get; set; }

        [XmlAttribute("romof")]
        public string romofNew { get; set; }

        [XmlElement("rom")]
        public List<rom> roms { get; set; }

        public string description { get; set; }

        [XmlElement("softwarelist")]
        public List<softwarelist> softwarelists { get; set; }

        [XmlElement("disk")]
        public List<disk> disk { get; set; }

        [XmlElement("device")]
        public List<device> devices { get; set; }

        [XmlElement("driver")]
        public driver driver { get; set; }

        [XmlElement("video")]
        public video video { get; set; }

        [XmlElement("display")]
        public List<display> display { get; set; }

        [XmlElement("input")]
        public input input { get; set; }

        [XmlElement("device_ref")]
        public List<device_ref> device_ref { get; set; }

        [XmlElement("romof")]
        public string romof { get; set; }

        /*
        <input players="2" control="lightgun" buttons="1" coins="4"/>
        <input players="2" coins="4">
			<control type="lightgun" player="1" buttons="1" minimum="0" maximum="255" sensitivity="70" keydelta="10"/>
			<control type="lightgun" player="2" buttons="1" minimum="0" maximum="255" sensitivity="70" keydelta="10"/>
		</input>
         */
        public override string ToString()
        {
            return name;
        }
    }

    public class device_ref
    {
        [XmlAttribute("name")]
        public string name { get; set; }
    }

    public class input
    {
        public override string ToString()
        {
            return players;
        }

        [XmlAttribute("players")]
        public string players { get; set; }

        [XmlAttribute("coins")]
        public string coins { get; set; }

        [XmlAttribute("service")]
        public string service { get; set; }

        [XmlAttribute("tilt")]
        public string tilt { get; set; }

        [XmlAttribute("control")]
        public string control { get; set; }

        [XmlElement("control")]
        public List<control> controls { get; set; }
    }

    public class control
    {
        public override string ToString()
        {
            return type;
        }

        [XmlAttribute]
        public string type { get; set; }
    }




    public class display
    {
        public override string ToString()
        {
            return tag;
        }

        [XmlAttribute]
        public string tag { get; set; }

        [XmlAttribute]
        public string rotate { get; set; }
    }

    public class video
    {
        public override string ToString()
        {
            return orientation;
        }

        [XmlAttribute]
        public string screen { get; set; }

        [XmlAttribute]
        public string orientation { get; set; }
    }

    public class driver
    {
        public override string ToString()
        {
            return status;
        }

        [XmlAttribute]
        public string status { get; set; }
    }

    public class disk
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string sha1 { get; set; }

        [XmlAttribute]
        public string region { get; set; }

        [XmlAttribute]
        public string index { get; set; }

        [XmlAttribute]
        public string writable { get; set; }
    }

    public class device
    {
        public override string ToString()
        {
            return type;
        }

        [XmlAttribute]
        public string type { get; set; }

        [XmlAttribute]
        public string tag { get; set; }
    }

    public class softwarelist
    {
        public override string ToString()
        {
            return name;
        }

        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string status { get; set; }

    }

    public class rom
    {
        [XmlAttribute]
        public string name { get; set; }

        [XmlAttribute]
        public string crc { get; set; }

        [XmlAttribute]
        public string status { get; set; }

        public override string ToString()
        {
            return name;
        }
    }

}
