using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using emulatorLauncher;
using System.IO;
using System.IO.Compression;

namespace DataFilesTool
{
    public static class EmulatorLauncherMameCrcFile
    {
        public static void CreateMameCrcsFile(string path)
        {
            Dictionary<string, custommame> list = new Dictionary<string, custommame>();
            
            string[] names = new string[] { "mame2003-plus", "mame", "mame2016", "mame2010", "mame2003", "mame2010", "mame2014", "mame2000", "fbneo", "fbalpha" }; // "mame2000", 

            foreach (var gname in names)
            {
                string fileName = Path.Combine(path, gname + ".xml.gz");
                if (!File.Exists(fileName))
                    fileName = Path.Combine(path, gname + ".xml");

                mame gamelist = null;

                try 
                {
                    gamelist = XmlSerializerExtensions.FromXml<mame>(fileName);
                }
                catch { }
                
                if (gamelist == null)
                {
                    Console.WriteLine("[Warning] " + fileName + " could not be loaded");
                    continue;
                }

                Console.WriteLine("Loaded " + fileName);

                if (gamelist.games != null)
                {
                    foreach (var game in gamelist.games)
                    {
                        if (game.runnable == "no" || game.isbios == "yes" || game.isdevice == "yes")
                            continue;

                     //   if (game.disk != null && game.disk.Count > 0)
                     //       continue;

                        custommame mm;
                        if (!list.TryGetValue(game.name, out mm))
                        {
                            mm = new custommame() { name = game.name };
                            list[game.name] = mm;
                        }

                        mm.mame.Add(new mameversion() { version = gname, roms = game.roms, driverStatus = game.driver == null ? "good" : game.driver.status });
                    }
                }

                if (gamelist.machines != null)
                {
                    foreach (var game in gamelist.machines)
                    {
                        if (game.runnable == "no" || game.isbios == "yes" || game.isdevice == "yes")
                            continue;

                        if (game.softwarelists != null && game.softwarelists.Count > 0)
                        {
                            // Not a game
                            continue;
                        }
                        /*
                        if (game.devices != null && game.devices.Count > 0)
                        {
                            // Not a game
                            continue;
                        }

                        if (game.disk != null && game.disk.Count > 0)
                            continue;
                        */
                        custommame mm;
                        if (!list.TryGetValue(game.name, out mm))
                        {
                            mm = new custommame() { name = game.name };
                            list[game.name] = mm;
                        }
                        mm.mame.Add(new mameversion() { version = gname, roms = game.roms, driverStatus = game.driver == null ? "good" : game.driver.status });
                    }
                }
            }

            var items = list.Values.ToList();

            var tmpc = list.Values.Where(v => v.name == "gauntdl").ToList();

            // Sort by emulation quality ( driver status )
            foreach (var item in items)
            {
                var tmp = item.mame.OrderBy(m => GetSortOrder(m)).ToList();
                if (!tmp.SequenceEqual(item.mame))
                    item.mame = tmp;
            }
           
            foreach (var item in items.ToArray())
            {
                int count = item.mame.Count;

                for (int i = 1; i < item.mame.Count; i++)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (item.mame[i].crc == item.mame[j].crc)
                        {
                            item.mame[j].version =
                                string.Join(",",
                                item.mame[j].version
                                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Concat(item.mame[i].version.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                                .Distinct()
                                .ToArray());
                            
                            item.mame.RemoveAt(i);
                            i--;
                            break;
                        }
                    }
                }
            }

            // Retirer tout les jeux dont tous les crc sont identiques
            // items.RemoveAll(l => l.mame.Count > 1 && l.mame.All(m => m.crc == l.mame.First().crc));

            // Retirer les CRC s'il n'y a qu'un seul element
            foreach (var ff in items)
            {
                if (ff.mame.Count == 1)
                {
                    ff.version = ff.mame.First().version;
                    ff.mame.Clear();
                }

            }

            items.RemoveAll(l => l.version == "mame");

            string xmll = items.ToXml();
            xmll = xmll.Replace("ArrayOfGame>", "games>");

            string destFileName = Path.Combine(Path.GetDirectoryName(path), "output", "mamecrcs.xml");
            File.WriteAllText(destFileName, xmll);
            CompressToGZip(destFileName, destFileName + ".gz");

            Console.WriteLine("Wrote : " + destFileName);
        }
        
        static int GetSortOrder(mameversion s)
        {
            if (s.version == "mame2016")
                return 10;

            if (s.version == "mame2014")
                return 11;

            switch (s.driverStatus)
            {
                case "good":
                    return 0;
                case "imperfect":
                    return 2;
                case "preliminary":
                    return 3;
                case "protection":
                    return 4;
            }

            return 5;
        }

        static void CompressToGZip(string filePath, string outputPath)
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);

            using (FileStream inputStream = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            using (FileStream outputStream = new FileStream(outputPath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
            using (GZipStream gzip = new GZipStream(outputStream, CompressionMode.Compress))
            {
                inputStream.CopyTo(gzip);
            }
        }
    }

    [XmlType("game")]
    [XmlRoot("game")]
    public class custommame
    {
        public custommame()
        {
            mame = new List<mameversion>();
        }

        [XmlAttribute("id")]
        public string name { get; set; }

        [XmlAttribute("core")]
        public string version { get; set; }

        [XmlElement("rom")]
        public List<mameversion> mame { get; set; }

        public override string ToString()
        {
            return name;
        }
    }

    public class mameversion
    {
        public override string ToString()
        {
            return version;
        }

        [XmlIgnore]
        public string driverStatus { get; set; }

        [XmlAttribute("core")]
        public string version { get; set; }

        [XmlAttribute("crc")]
        public string crc
        {
            get
            {
                if (_roms != null)
                    return string.Join("-", _roms.Where(v => v.crc != null).Select(v => v.crc).OrderBy(v => v).ToArray());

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


}
