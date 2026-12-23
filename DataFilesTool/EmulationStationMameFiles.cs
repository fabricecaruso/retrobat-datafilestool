using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using emulatorLauncher;
using System.Xml.Linq;

namespace DataFilesTool
{
    class EmulationStationMameFiles
    {        
        public static void CreateMameNamesFrom(string path)
        {
            // triforce, daphne, model3, model2, naomi2, hikaru, gaelco, cave3rd, namco2x6 ?
            string[] names = new string[] { "mame2000", "mame2003", "mame2003-plus", "mame2010", "mame2014", "mame2016", "mame0280", "mame", "hbmame",  "fbneo", "fbalpha", "atomiswave", "naomi" };

            var bioses = new List<string>();
            var devices = new List<string>();
            var roms = new Dictionary<string, MameName>();

            foreach (var gname in names)
            {
                string fileName = Path.Combine(path, gname + ".xml.gz");
                if (!File.Exists(fileName))
                    fileName = Path.Combine(path, gname + ".xml");

                mame gamelist = null;

                try
                {
                    if (File.Exists(fileName))
                        gamelist = XmlSerializerExtensions.FromXml<mame>(fileName);
                }
                catch { }

                if (gamelist == null)
                {
                    Console.WriteLine("[Warning] " + fileName + " could not be loaded");
                    continue;
                }

                Console.WriteLine("Loaded " + fileName);

                if (gamelist.games != null && gamelist.games.Any())
                {
                    foreach (var game in gamelist.games)
                    {                        
                        if (game.isbios == "yes" || game.isdevice == "yes" || game.runnable == "no")
                        {
                            MameName mnb;
                            if (!roms.TryGetValue(game.name, out mnb))
                            {
                                mnb = new MameName() { RomName = game.name, DisplayName = game.description };
                                roms[game.name] = mnb;
                            }

                            mnb.Bios = game.isbios == "yes" || game.runnable == "no";
                            mnb.Device = game.isdevice == "yes";
                            SetCloneOf(mnb, game.cloneof, gname);

                            continue;
                        }

                        if (game.runnable == "no" || game.isbios == "yes" || game.isdevice == "yes" || (game.softwarelists != null && game.softwarelists.Count > 0) || (game.devices != null && game.devices.Count > 0))
                        {
                            roms.Remove(game.name);
                            continue;
                        }

                        if (string.IsNullOrEmpty(game.name) || string.IsNullOrEmpty(game.description))
                            continue;

                        MameName mn;
                        if (!roms.TryGetValue(game.name, out mn))
                        {
                            mn = new MameName() { RomName = game.name, DisplayName = game.description };
                            roms[game.name] = mn;
                        }

                        mn.Cores.Add(new MameNameCore() { id = gname, roms = game.roms, driverStatus = game.driver == null ? "good" : game.driver.status });

                        //if (game.input != null && (game.input.control == "lightgun" || (game.input.controls != null && game.input.controls.Any(c => c.type == "lightgun"))))
                        //mn.Lightgun = true;

                        if (game.video != null && game.video.orientation == "vertical")
                            mn.Vertical = true;

                        SetCloneOf(mn, game.cloneof, gname);

                        if (game.display != null && game.display.Any(d => d.tag == "screen"))
                        {
                            var rotate = game.display.First(d => d.tag == "screen").rotate;
                            if (rotate == "90" || rotate == "270")
                                mn.Vertical = true;
                        }                      
                    }
                }

                if (gamelist.machines != null && gamelist.machines.Any())
                {              
                    foreach (var game in gamelist.machines)
                    {
                        if (game.isbios == "yes" || game.isdevice == "yes")
                        {
                            MameName mnb;
                            if (!roms.TryGetValue(game.name, out mnb))
                            {
                                mnb = new MameName() { RomName = game.name, DisplayName = game.description };
                                roms[game.name] = mnb;
                            }

                            mnb.Bios = game.isbios == "yes";
                            mnb.Device = game.isdevice == "yes";
                            SetCloneOf(mnb, game.cloneof, gname);
                            continue;
                        }
                        
                        if (game.runnable == "no" || game.isbios == "yes" || game.isdevice == "yes")
                        {                            
                            roms.Remove(game.name);
                            continue;
                        }
        
                        int coins = 0;
                        int.TryParse(game.input?.coins ?? "0", out coins);
                        bool hasSoftwareList = game.softwarelists != null && game.softwarelists.Count > 0;
                        bool hasDevice = game.devices != null && game.devices.Count(d => d.type == "cartridge" || d.type == "floppydisk" || d.type == "cassette" || d.type == "quickload" || d.type == "snapshot") > 0;
                        bool ismechanical = game.ismechanical == "yes";

                        bool isDevice = coins == 0 && !ismechanical && (hasSoftwareList || hasDevice);
                        if (isDevice)
                        {
                            MameName mnb;
                            if (!roms.TryGetValue(game.name, out mnb))
                            {
                                mnb = new MameName() { RomName = game.name, DisplayName = game.description };
                                roms[game.name] = mnb;
                            }

                            mnb.Device = true;
                            mnb.Bios = false;
                            SetCloneOf(mnb, game.cloneof, gname);
                            continue;
                        }
                        
            
                        if (string.IsNullOrEmpty(game.name) || string.IsNullOrEmpty(game.description))
                            continue;

                        MameName mn;
                        if (!roms.TryGetValue(game.name, out mn))
                        {
                            mn = new MameName() { RomName = game.name, DisplayName = game.description };
                            roms[game.name] = mn;
                        }

                        mn.Cores.Add(new MameNameCore() { id = gname, roms = game.roms, driverStatus = game.driver == null ? "good" : game.driver.status });

                        SetCloneOf(mn, game.cloneof, gname);

                        if (game.video != null && game.video.orientation == "vertical")
                            mn.Vertical = true;

                        if (game.display != null && game.display.Any(d => d.tag == "screen"))
                        {
                            var rotate = game.display.First(d => d.tag == "screen").rotate;
                            if (rotate == "90" || rotate == "270")
                                mn.Vertical = true;
                        }
                    }
                }
            }

            // Sort by emulation quality ( driver status )
            foreach (var item in roms.Values)
            {
                var tmp = item.Cores.OrderBy(m => m.GetSortOrder()).ToList();
                if (!tmp.SequenceEqual(item.Cores))
                    item.Cores = tmp;
            }


            foreach (var item in roms.Values.ToArray())
            {
                int count = item.Cores.Count;

                for (int i = 1; i < item.Cores.Count; i++)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (item.Cores[i].crc == item.Cores[j].crc)
                        {
                            if (item.Cores[j].driverStatus != item.Cores[i].driverStatus)
                                continue;

                            item.Cores[j].id =
                                string.Join(",",
                                item.Cores[j].id
                                .Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Concat(item.Cores[i].id.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                                .Distinct()
                                .ToArray());

                            item.Cores.RemoveAt(i);
                            i--;
                            break;
                        }
                    }
                }
            }
          
            foreach (var ff in roms.Values)
            {
                if (ff.Bios || ff.Device)
                    ff.DisplayName = null;

                if (ff.Cores.Count == 1)
                    ff.Cores[0].roms.Clear();

                ff.Cores.Clear();
            }

            var mame = roms.OrderBy(r => r.Key).Select(r => r.Value).ToList();
            
            int cnt = roms.Count(r => r.Value.Wheel);

            var xml = mame.ToXml();
            xml = xml.Replace("ArrayOfRom>", "roms>");

            string directory = Path.Combine(Path.GetDirectoryName(path), "output");
            
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(Path.Combine(directory, "arcaderoms.xml"), xml);
        }

        // Parent/clone relation: the first source of this list that knows the game decides, "no parent" included
        static readonly string[] cloneOfPriority = new string[] { "mame", "fbneo", "mame2003-plus", "hbmame", "mame0280", "mame2016", "mame2014", "mame2010", "mame2003", "mame2000", "fbalpha", "atomiswave", "naomi" };

        static void SetCloneOf(MameName mn, string cloneof, string source)
        {
            int priority = Array.IndexOf(cloneOfPriority, source);
            if (priority < 0)
                priority = cloneOfPriority.Length;

            if (priority >= mn.CloneOfPriority)
                return;

            mn.CloneOf = string.IsNullOrEmpty(cloneof) ? null : cloneof;
            mn.CloneOfPriority = priority;
        }
    }
}
