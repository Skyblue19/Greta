using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;


namespace BlendShapes
{
    public static class ConfigFileReaders
    {
        // Folder of the package's default configuration files, under a Resources folder.
        public const string ResourcesFolder = "GretaUnity/";

        // Text of a configuration file, looked up in this order:
        // 1. StreamingAssets/<name>.ini or <name>.txt of the project: lets a project override a default file,
        //    and edit it in a build without reimporting;
        // 2. the TextAsset given in the inspector;
        // 3. Resources/GretaUnity/<name> (default files shipped with the GretaUnity package).
        // Returns null if none is found.
        public static string LoadText(string name, Object asset = null)
        {
            foreach (string ext in new[] { ".ini", ".txt" })
            {
                string path = Path.Combine(Application.streamingAssetsPath, name + ext);
                if (File.Exists(path)) return File.ReadAllText(path);
            }
            if (asset is TextAsset text) return text.text;
            TextAsset resource = Resources.Load<TextAsset>(ResourcesFolder + name);
            return resource != null ? resource.text : null;
        }

        private static string[] Lines(string text)
        {
            return text == null ? new string[0] : text.Replace("\r", "").Split('\n');
        }

        // Ligne valide : non vide, ne commence pas par #, contient =
        private static bool IsValidLine(string line)
        {
            string t = line.Trim();
            return !string.IsNullOrWhiteSpace(t) && !t.StartsWith("#") && t.Contains("=");
        }

        // Lecture blendshapes : clé = val1:poids,val2:poids,...
        public static Dictionary<string, (string name, float weight)[]> FileReader(string path)
        {
            return BlendshapeMapping(File.ReadAllText(path));
        }

        public static Dictionary<string, (string name, float weight)[]> BlendshapeMapping(string text)
        {
            var dict = new Dictionary<string, (string name, float weight)[]>();
            foreach (string line in Lines(text))
            {
                if (!IsValidLine(line)) continue;

                string stripped = Regex.Replace(line, @"\s", "");
                string[] split = stripped.Split('=');
                if (split.Length < 2) continue;

                string key = split[0];
                string[] values = split[1].Split(',');

                var entries = new List<(string name, float weight)>();
                foreach (var v in values)
                {
                    if (string.IsNullOrEmpty(v)) continue;
                    string[] tmp = v.Split(':');
                    float w = tmp.Length > 1 ? float.Parse(tmp[1], System.Globalization.CultureInfo.InvariantCulture) : 1f;
                    entries.Add((tmp[0], w));
                }
                dict[key] = entries.ToArray();
            }
            return dict;
        }

        // Lecture bone mapping : clé = valeur (1:1)
        public static Dictionary<string, string> BoneMappingReader(string path)
        {
            return BoneMapping(File.ReadAllText(path));
        }

        public static Dictionary<string, string> BoneMapping(string text)
        {
            var mapping = new Dictionary<string, string>();
            foreach (string line in Lines(text))
            {
                if (!IsValidLine(line)) continue;

                string[] parts = line.Trim().Split('=');
                if (parts.Length == 2)
                    mapping[parts[0].Trim()] = parts[1].Trim();
            }
            return mapping;
        }
    }
}