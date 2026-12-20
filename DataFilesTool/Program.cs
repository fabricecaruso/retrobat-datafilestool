using System;
using System.IO;

namespace DataFilesTool
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = args.Length > 1 ? args[1] : FindInputPath();

            switch ((args[0] ?? "").Replace("-", "").ToLowerInvariant())
            {
                case "buildmamenames":
                    EmulationStationMameFiles.CreateMameNamesFrom(path);
                    return;
                case "buildmamecrcs":
                    EmulatorLauncherMameCrcFile.CreateMameCrcsFile(path);
                    return;
            }

            Console.WriteLine("usage :");
            Console.WriteLine("  -buildmamecrcs <path of xml files> ( mame.xml, mame2000.xml, mame2003-plus.xml, [...], mame2016.xml)");
            Console.WriteLine("  -buildmamenames <path of xml files>");
        }

        static string[] pathsToTry = new string[]
        {
            ".",
            ".\\input",
            ".\\..\\input",
            ".\\..\\..",
            ".\\..\\..\\input",
                ".\\..\\..\\..",
            ".\\..\\..\\..\\input"
        };

        static string[] filesToExpect = new string[]
        {
            "mame.xml.gz",
            "mame.xml"
        };

        private static string FindInputPath()
        {
            string dir = Path.GetDirectoryName(typeof(Program).Assembly.Location);
            foreach (var relativePathToTry in pathsToTry)
            {
                string pathToTest = Path.GetFullPath(Path.Combine(dir, relativePathToTry));
                foreach (var fileToExpect in filesToExpect)
                {
                    if (File.Exists(Path.Combine(pathToTest, fileToExpect)))
                        return pathToTest;
                }
            }

            return null;
        }
    }
}